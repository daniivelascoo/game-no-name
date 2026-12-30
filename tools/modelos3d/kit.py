"""Kit de modelado procedural en Blender (bpy) para La Última Llama 3D (D-046).

Un cuerpo se describe como un grafo de articulaciones con radio: de él salen a la vez la malla (modificador Skin,
«mesh construction») y el esqueleto (los mismos segmentos son los huesos, «rigged 3D mesh»). Los pesos de cada
vértice se calculan por distancia a los huesos. Los accesorios rígidos (armas, armaduras, cristales) se unen a la
malla pegados a un hueso. Los materiales solo llevan un nombre «textura__color[__emit]»: Godot los sustituye por
materiales PBR con las texturas de art/pbr (ver Game/scripts/Render3D/MaterialLibrary.cs).

Convenciones: Z arriba, el modelo mira a -Y, 1 unidad = 1 casilla del juego.
"""
import math
import bpy
import bmesh
from mathutils import Vector, Quaternion, Matrix

FPS = 24


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.context.scene.render.fps = FPS


def material(name):
    """Material por nombre: «steel», «cloth__3a4a8a», «crystal__8a4ad8__emit»."""
    mat = bpy.data.materials.get(name)
    if mat is None:
        mat = bpy.data.materials.new(name)
        parts = name.split("__")
        if len(parts) > 1 and len(parts[1]) == 6:
            c = [int(parts[1][i:i + 2], 16) / 255 for i in (0, 2, 4)]
            mat.diffuse_color = (*c, 1)
    return mat


# ------------------------------------------------------------------ cuerpo (malla + esqueleto)

class Body:
    def __init__(self, name):
        self.name = name
        self.joints = {}      # nombre -> (Vector, (rx, ry))
        self.bones = []       # (hueso, cabeza, cola, padre, material)
        self.parts = []       # (objeto, hueso)

    def joint(self, name, pos, radius):
        r = radius if isinstance(radius, tuple) else (radius, radius)
        self.joints[name] = (Vector(pos), r)
        return self

    def bone(self, name, head, tail, parent=None, mat="cloth"):
        self.bones.append((name, head, tail, parent, mat))
        return self

    def mirror(self):
        """Duplica las articulaciones y huesos con «.L» como «.R» (espejo en X)."""
        for name, (p, r) in list(self.joints.items()):
            if name.endswith(".L"):
                self.joints[name[:-2] + ".R"] = (Vector((-p.x, p.y, p.z)), r)
        for (b, h, t, par, mat) in list(self.bones):
            if b.endswith(".L"):
                sw = lambda s: s[:-2] + ".R" if s and s.endswith(".L") else s
                self.bones.append((sw(b), sw(h), sw(t), sw(par), mat))
        return self

    def attach(self, obj, bone):
        self.parts.append((obj, bone))
        return obj

    # ---------------------------------------------------------- construcción
    def build(self, subdiv=1):
        names = list(self.joints)
        index = {n: i for i, n in enumerate(names)}
        me = bpy.data.meshes.new(self.name + "_skin")
        me.from_pydata([self.joints[n][0] for n in names], [(index[h], index[t]) for (_, h, t, _, _) in self.bones], [])
        ob = bpy.data.objects.new(self.name, me)
        bpy.context.collection.objects.link(ob)
        ob.modifiers.new("skin", "SKIN")
        for i, n in enumerate(names):
            me.skin_vertices[0].data[i].radius = self.joints[n][1]
        me.skin_vertices[0].data[0].use_root = True
        if subdiv:
            ob.modifiers.new("sub", "SUBSURF").levels = subdiv
        dg = bpy.context.evaluated_depsgraph_get()
        mesh = bpy.data.meshes.new_from_object(ob.evaluated_get(dg))
        ob.modifiers.clear()
        ob.data = mesh
        # Material de cada cara: el del hueso más cercano.
        mats = sorted({b[4] for b in self.bones})
        for m in mats:
            ob.data.materials.append(material(m))
        segs = [(self.joints[h][0], self.joints[t][0], mats.index(m), b) for (b, h, t, _, m) in self.bones]
        for poly in ob.data.polygons:
            c = poly.center
            poly.material_index = min(segs, key=lambda s: seg_dist(c, s[0], s[1]))[2]

        # Esqueleto con los mismos segmentos.
        arm = bpy.data.armatures.new(self.name + "_rig")
        ao = bpy.data.objects.new(self.name + "_rig", arm)
        bpy.context.collection.objects.link(ao)
        bpy.context.view_layer.objects.active = ao
        bpy.ops.object.mode_set(mode="EDIT")
        for (b, h, t, par, _) in self.bones:
            eb = arm.edit_bones.new(b)
            eb.head = self.joints[h][0]
            eb.tail = self.joints[t][0]
            if (eb.tail - eb.head).length < 1e-4:
                eb.tail = eb.head + Vector((0, 0, 0.05))
            eb.align_roll(Vector((0, -1, 0)) if abs((eb.tail - eb.head).normalized().y) < 0.9 else Vector((0, 0, 1)))
        for (b, _, _, par, _) in self.bones:
            if par:
                arm.edit_bones[b].parent = arm.edit_bones[par]
        bpy.ops.object.mode_set(mode="OBJECT")

        # Accesorios rígidos: se unen a la malla con peso 1 en su hueso.
        part_groups = []
        for obj, bone in self.parts:
            for m in obj.data.materials:
                if m.name not in [x.name for x in ob.data.materials]:
                    ob.data.materials.append(m)
            part_groups.append((len(obj.data.vertices), bone))
        base_count = len(ob.data.vertices)
        if self.parts:
            bpy.ops.object.select_all(action="DESELECT")
            for obj, _ in self.parts:
                obj.select_set(True)
            ob.select_set(True)
            bpy.context.view_layer.objects.active = ob
            bpy.ops.object.join()

        # Pesos: malla blanda por distancia a los huesos (los dos más cercanos); accesorios, rígidos.
        groups = {b[0]: ob.vertex_groups.new(name=b[0]) for b in self.bones}
        bone_segs = [(self.joints[h][0], self.joints[t][0], b) for (b, h, t, _, _) in self.bones]
        for v in ob.data.vertices[:base_count]:
            ds = sorted(((seg_dist(v.co, a, c), b) for a, c, b in bone_segs))[:2]
            w0 = 1 / (ds[0][0] + 1e-3) ** 3
            w1 = 1 / (ds[1][0] + 1e-3) ** 3
            groups[ds[0][1]].add([v.index], w0 / (w0 + w1), "REPLACE")
            groups[ds[1][1]].add([v.index], w1 / (w0 + w1), "ADD")
        start = base_count
        for count, bone in part_groups:
            groups[bone].add(list(range(start, start + count)), 1.0, "REPLACE")
            start += count
        for poly in ob.data.polygons:
            poly.use_smooth = True
        ob.parent = ao
        ob.modifiers.new("arm", "ARMATURE").object = ao
        return ao, ob


def seg_dist(p, a, b):
    ab = b - a
    t = 0.0 if ab.length_squared < 1e-9 else max(0.0, min(1.0, (p - a).dot(ab) / ab.length_squared))
    return (p - (a + ab * t)).length


# ------------------------------------------------------------------ primitivas (accesorios y escenario)

def _finish(obj, mat, loc, rot, scale, bevel=0.0):
    obj.location = loc
    obj.rotation_euler = [math.radians(a) for a in rot]
    obj.scale = scale
    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    if bevel > 0:
        m = obj.modifiers.new("bevel", "BEVEL")
        m.width = bevel
        m.segments = 2
        bpy.ops.object.modifier_apply(modifier="bevel")
    obj.data.materials.clear()
    obj.data.materials.append(material(mat))
    for p in obj.data.polygons:
        p.use_smooth = True
    obj.select_set(False)
    return obj


def box(mat, loc, size, rot=(0, 0, 0), bevel=0.01):
    bpy.ops.mesh.primitive_cube_add(size=1)
    return _finish(bpy.context.active_object, mat, loc, rot, size, bevel)


def cyl(mat, loc, radius, depth, rot=(0, 0, 0), verts=12, scale=(1, 1, 1), bevel=0.0):
    bpy.ops.mesh.primitive_cylinder_add(vertices=verts, radius=radius, depth=depth)
    return _finish(bpy.context.active_object, mat, loc, rot, scale, bevel)


def cone(mat, loc, r1, r2, depth, rot=(0, 0, 0), verts=10, scale=(1, 1, 1)):
    bpy.ops.mesh.primitive_cone_add(vertices=verts, radius1=r1, radius2=r2, depth=depth)
    return _finish(bpy.context.active_object, mat, loc, rot, scale)


def sphere(mat, loc, radius, scale=(1, 1, 1), rot=(0, 0, 0), seg=16):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=seg, ring_count=seg // 2, radius=radius)
    return _finish(bpy.context.active_object, mat, loc, rot, scale)


def ico(mat, loc, radius, scale=(1, 1, 1), rot=(0, 0, 0), sub=1, noise=0.0, seed=0):
    """Icosfera con ruido: rocas y cristales irregulares."""
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=sub, radius=radius)
    obj = bpy.context.active_object
    if noise > 0:
        import random
        r = random.Random(seed)
        for v in obj.data.vertices:
            v.co *= 1 + (r.random() - 0.5) * noise
    return _finish(obj, mat, loc, rot, scale)


def crystal(mat, loc, height, radius, rot=(0, 0, 0)):
    """Cristal: prisma hexagonal con punta."""
    bpy.ops.mesh.primitive_cone_add(vertices=6, radius1=radius, radius2=0, depth=height * 0.35)
    tip = bpy.context.active_object
    tip.location = (0, 0, height * 0.825)
    bpy.ops.object.transform_apply(location=True)
    bpy.ops.mesh.primitive_cylinder_add(vertices=6, radius=radius, depth=height * 0.65)
    body = bpy.context.active_object
    body.location = (0, 0, height * 0.325)
    bpy.ops.object.transform_apply(location=True)
    tip.select_set(True)
    body.select_set(True)
    bpy.context.view_layer.objects.active = body
    bpy.ops.object.join()
    obj = bpy.context.active_object
    obj.data.materials.clear()
    obj.data.materials.append(material(mat))
    obj.location = loc
    obj.rotation_euler = [math.radians(a) for a in rot]
    bpy.ops.object.transform_apply(location=True, rotation=True)
    obj.select_set(False)
    return obj


def torus(mat, loc, major, minor, rot=(0, 0, 0), scale=(1, 1, 1)):
    bpy.ops.mesh.primitive_torus_add(major_radius=major, minor_radius=minor, major_segments=24, minor_segments=8)
    return _finish(bpy.context.active_object, mat, loc, rot, scale)


def plane_strip(mat, points, width):
    """Tira plana que sigue una línea de puntos (capas, bufandas, alas)."""
    bm = bmesh.new()
    left, right = [], []
    for p in points:
        p = Vector(p)
        left.append(bm.verts.new(p + Vector((-width / 2, 0, 0))))
        right.append(bm.verts.new(p + Vector((width / 2, 0, 0))))
    for i in range(len(points) - 1):
        bm.faces.new((left[i], right[i], right[i + 1], left[i + 1]))
    me = bpy.data.meshes.new("strip")
    bm.to_mesh(me)
    obj = bpy.data.objects.new("strip", me)
    bpy.context.collection.objects.link(obj)
    sol = obj.modifiers.new("sol", "SOLIDIFY")
    sol.thickness = 0.015
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.modifier_apply(modifier="sol")
    obj.data.materials.append(material(mat))
    return obj


# ------------------------------------------------------------------ animación

def world_rot(ao, bone, axis, deg):
    """Cuaternión local de un hueso para girarlo «deg» grados sobre un eje del espacio del esqueleto."""
    rest = ao.data.bones[bone].matrix_local.to_quaternion()
    return rest.inverted() @ Quaternion(Vector(axis), math.radians(deg)) @ rest


class Clip:
    """Una acción: claves de rotación (eje y grados) y de posición por hueso."""

    def __init__(self, ao, name, frames, loop=True):
        self.ao, self.frames, self.loop = ao, frames, loop
        self.action = bpy.data.actions.new(name + ("_loop" if loop else ""))
        self.action.use_fake_user = True
        if ao.animation_data is None:
            ao.animation_data_create()
        ao.animation_data.action = self.action
        for pb in ao.pose.bones:
            pb.rotation_mode = "QUATERNION"
            pb.rotation_quaternion = Quaternion()
            pb.location = Vector()
            pb.keyframe_insert("rotation_quaternion", frame=1)
            pb.keyframe_insert("location", frame=1)
            pb.keyframe_insert("rotation_quaternion", frame=frames + 1)
            pb.keyframe_insert("location", frame=frames + 1)

    def rot(self, bone, keys, axis=(1, 0, 0)):
        """keys: [(fotograma, grados), ...]"""
        if bone not in self.ao.pose.bones:
            return self
        pb = self.ao.pose.bones[bone]
        for f, deg in keys:
            pb.rotation_quaternion = world_rot(self.ao, bone, axis, deg)
            pb.keyframe_insert("rotation_quaternion", frame=f)
        return self

    def loc(self, bone, keys):
        """keys: [(fotograma, (x, y, z) en el espacio del esqueleto)]"""
        if bone not in self.ao.pose.bones:
            return self
        pb = self.ao.pose.bones[bone]
        rest = self.ao.data.bones[bone].matrix_local.to_quaternion()
        for f, v in keys:
            pb.location = rest.inverted() @ Vector(v)
            pb.keyframe_insert("location", frame=f)
        return self

    def wave(self, bone, amplitude, phase=0.0, axis=(1, 0, 0), offset=0.0, cycles=1):
        """Oscilación en bucle: 9 claves por ciclo."""
        keys = []
        for i in range(9):
            t = i / 8
            keys.append((1 + t * self.frames, offset + amplitude * math.sin(2 * math.pi * (t * cycles + phase))))
        return self.rot(bone, keys, axis)

    def bob(self, bone, amplitude, phase=0.0, cycles=2):
        keys = []
        for i in range(9):
            t = i / 8
            keys.append((1 + t * self.frames, (0, 0, amplitude * math.sin(2 * math.pi * (t * cycles + phase)))))
        return self.loc(bone, keys)


def export(ao, path):
    ao.animation_data.action = None
    for pb in ao.pose.bones:
        pb.rotation_quaternion = Quaternion()
        pb.location = Vector()
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.export_scene.gltf(filepath=path, export_format="GLB", export_animations=True,
                              export_animation_mode="ACTIONS", export_apply=False, use_selection=False)


def export_static(path):
    """Une todas las mallas en una (una malla con varios materiales: el juego la reparte en MultiMesh)."""
    meshes = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    bpy.ops.object.select_all(action="DESELECT")
    for o in meshes:
        o.select_set(True)
    bpy.context.view_layer.objects.active = meshes[0]
    if len(meshes) > 1:
        bpy.ops.object.join()
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.export_scene.gltf(filepath=path, export_format="GLB", export_animations=False, use_selection=False)
