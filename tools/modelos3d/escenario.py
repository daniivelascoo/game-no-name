"""Piezas del escenario 3D del Bosque Umbrío (D-046): árboles, rocas, tocones, helechos, hierba, setas,
cristales del Vacío, piedras rúnicas, cofre, ruinas y la Cabaña de Raíces. Sin esqueleto.
Salida: src/Game/art/models/props/<id>.glb. Uso: /opt/bpyenv/bin/python tools/modelos3d/escenario.py [id ...]
"""
import os
import random
import sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *  # noqa: F401,F403
from kit import _finish

OUT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", "src", "Game", "art", "models", "props"))
LEAVES = "leaves__cut"
VOID = "crystal__8a4ad8__emit"
VOID_BRIGHT = "crystal__c8a0ff__emit"


def save(name):
    os.makedirs(OUT, exist_ok=True)
    export_static(os.path.join(OUT, f"{name}.glb"))
    print("pieza", name)


def leaf_card(loc, size, rot):
    """Dos planos cruzados con la textura de hojas (recortada por transparencia)."""
    objs = []
    for extra in (0, 90):
        bpy.ops.mesh.primitive_plane_add(size=1)
        o = bpy.context.active_object
        objs.append(_finish(o, LEAVES, loc, (rot[0] + 90, rot[1], rot[2] + extra), (size, size, size)))
    return objs


def trunk(seed, height, radius, branches, lean=0.0):
    """Tronco con raíces y ramas, hecho con el modificador Skin (mismo sistema que los cuerpos)."""
    r = random.Random(seed)
    b = Body(f"tronco{seed}")
    b.joint("base", (0, 0, 0), radius * 1.6)
    b.joint("mid", (lean * 0.3, 0, height * 0.45), radius)
    b.joint("top", (lean, r.uniform(-0.2, 0.2), height), radius * 0.45)
    b.bone("t0", "base", "mid", None, "bark")
    b.bone("t1", "mid", "top", "t0", "bark")
    for i in range(4):                                                                             # raíces
        a = i / 4 * math.tau + r.uniform(-0.3, 0.3)
        b.joint(f"root{i}", (math.cos(a) * radius * 3.2, math.sin(a) * radius * 3.2, -0.05), radius * 0.35)
        b.bone(f"r{i}", "base", f"root{i}", "t0", "bark")
    tips = []
    for i in range(branches):
        a = i / branches * math.tau + r.uniform(-0.4, 0.4)
        z = height * r.uniform(0.55, 0.9)
        length = r.uniform(0.9, 1.6)
        b.joint(f"bs{i}", (lean * z / height, 0, z), radius * 0.6)
        tip = (math.cos(a) * length + lean * z / height, math.sin(a) * length, z + r.uniform(0.4, 1.0))
        b.joint(f"bt{i}", tip, radius * 0.18)
        b.bone(f"bb{i}", f"bs{i}", f"bt{i}", "t1", "bark")
        b.bone(f"bl{i}", "mid" if z < height * 0.6 else "top", f"bs{i}", "t0", "bark")
        tips.append(tip)
    ao, ob = b.build(subdiv=1)
    bpy.data.objects.remove(ao)
    ob.modifiers.clear()
    ob.vertex_groups.clear()
    tips.append((lean, 0, height))
    return ob, tips, r


def tree(name, seed, height, radius, branches, canopy, lean=0.0):
    reset()
    _, tips, r = trunk(seed, height, radius, branches, lean)
    for tx, ty, tz in tips:                                                                        # copa
        # Copa: un núcleo oscuro pequeño y muchas tarjetas de hojas recortadas alrededor (silueta irregular).
        ico("leaves__142a12", (tx, ty, tz + 0.15), canopy * 0.45, scale=(1, 1, 0.7), sub=2, noise=0.45, seed=seed + int(tz * 10))
        for j in range(9):
            leaf_card((tx + r.uniform(-0.6, 0.6) * canopy, ty + r.uniform(-0.6, 0.6) * canopy, tz + r.uniform(-0.2, 0.5)), canopy * r.uniform(0.7, 1.1), (r.uniform(-50, 50), r.uniform(-30, 30), r.uniform(0, 180)))
    for i in range(3):                                                                             # musgo en la base
        a = r.uniform(0, math.tau)
        ico("moss", (math.cos(a) * radius * 1.4, math.sin(a) * radius * 1.4, 0.1), radius * 0.8, scale=(1.2, 1.2, 0.35), noise=0.4, seed=seed + i)
    save(name)


def dead_tree(name, seed, height):
    """Árbol muerto con cristales del Vacío: anuncia la corrupción."""
    reset()
    trunk(seed, height, 0.22, 4, 0.4)
    r = random.Random(seed)
    for i in range(3):
        crystal(VOID, (r.uniform(-0.3, 0.3), r.uniform(-0.3, 0.3), r.uniform(0.2, 1.5)), r.uniform(0.3, 0.6), 0.07, rot=(r.uniform(-40, 40), r.uniform(-40, 40), 0))
    save(name)


def rock(name, seed, size, flat=0.6):
    reset()
    r = random.Random(seed)
    ico("stone", (0, 0, size * flat * 0.4), size, scale=(1, r.uniform(0.7, 1.0), flat), sub=3, noise=0.45, seed=seed)
    for i in range(r.randint(1, 3)):
        ico("stone", (r.uniform(-1, 1) * size, r.uniform(-1, 1) * size, size * 0.15), size * r.uniform(0.3, 0.5), scale=(1, 1, 0.6), sub=2, noise=0.5, seed=seed + 10 + i)
    save(name)


def stump(name):
    reset()
    trunk(77, 0.6, 0.35, 0)
    cyl("wood__6a4a2c", (0, 0, 0.62), 0.3, 0.04, verts=16)
    ico("moss", (0.15, 0.1, 0.62), 0.18, scale=(1, 1, 0.3), noise=0.3, seed=3)
    save(name)


def log(name):
    reset()
    cyl("bark", (0, 0, 0.3), 0.3, 2.6, rot=(0, 90, 15), verts=14)
    for x in (-1.3, 1.3):
        cyl("wood__6a4a2c", (x, 0.35 * x / 1.3 * 0.27, 0.3), 0.28, 0.02, rot=(0, 90, 15), verts=14)
    ico("moss", (0.2, 0, 0.55), 0.35, scale=(2.2, 1, 0.3), noise=0.3, seed=4)
    for i in range(3):
        mushroom_at((-0.6 + i * 0.4, 0.25, 0.45), 0.08, i)
    save(name)


def mushroom_at(loc, s, seed):
    r = random.Random(seed)
    x, y, z = loc
    cyl("bone__d8ccb0", (x, y, z + s * 0.8), s * 0.25, s * 1.6, verts=8)
    sphere("crystal__3ce0b0__emit", (x, y, z + s * 1.6), s, scale=(1, 1, 0.45), seg=10)


def mushrooms(name):
    reset()
    r = random.Random(5)
    for i in range(6):
        mushroom_at((r.uniform(-0.35, 0.35), r.uniform(-0.35, 0.35), 0), r.uniform(0.07, 0.16), i)
    save(name)


def fern(name, seed):
    reset()
    r = random.Random(seed)
    for i in range(7):
        a = i / 7 * 360 + r.uniform(-15, 15)
        bpy.ops.mesh.primitive_plane_add(size=1)
        o = bpy.context.active_object
        _finish(o, "leaves__cut", (0.35 * math.cos(math.radians(a)), 0.35 * math.sin(math.radians(a)), 0.3), (55, 0, a + 90), (0.35, 0.9, 1))
    save(name)


def grass(name, seed):
    reset()
    r = random.Random(seed)
    for i in range(5):
        leaf_card((r.uniform(-0.3, 0.3), r.uniform(-0.3, 0.3), 0.25), 0.55, (0, 0, r.uniform(0, 180)))
    save(name)


def crystals(name, seed, n):
    reset()
    r = random.Random(seed)
    ico("stone", (0, 0, 0.05), 0.4, scale=(1, 1, 0.3), noise=0.4, seed=seed)
    for i in range(n):
        crystal(VOID if i % 2 else VOID_BRIGHT, (r.uniform(-0.25, 0.25), r.uniform(-0.25, 0.25), 0), r.uniform(0.4, 1.1), r.uniform(0.06, 0.12),
                rot=(r.uniform(-25, 25), r.uniform(-25, 25), r.uniform(0, 60)))
    save(name)


def rune_stone(name):
    """Piedra rúnica: la cara grabada se llama «rune», y el juego la enciende o la apaga."""
    reset()
    box("stone", (0, 0, 0.9), (0.6, 0.35, 1.8), rot=(0, 3, 0), bevel=0.08)
    box("rune", (0, -0.18, 1.05), (0.25, 0.02, 0.6))
    box("rune", (0, -0.18, 1.05), (0.06, 0.021, 0.9))
    ico("moss", (0.15, 0, 1.78), 0.25, scale=(1.3, 1, 0.3), noise=0.3, seed=9)
    ico("stone", (0, 0, 0.05), 0.55, scale=(1, 0.8, 0.2), noise=0.3, seed=10)
    save(name)


def chest(name):
    reset()
    box("wood__5a3a20", (0, 0, 0.25), (0.8, 0.5, 0.5), bevel=0.02)
    for x in (-0.3, 0.3):
        box("steel__3a3632", (x, 0, 0.25), (0.06, 0.52, 0.52))
    box("gold__c8a050", (0, -0.26, 0.42), (0.1, 0.03, 0.12))
    save(name)
    reset()
    cyl("wood__5a3a20", (0, 0, 0), 0.25, 0.8, rot=(0, 90, 0), verts=12, scale=(1, 1, 1))
    for x in (-0.3, 0.3):
        cyl("steel__3a3632", (x, 0, 0), 0.26, 0.06, rot=(0, 90, 0), verts=12)
    save(name + "_tapa")


def ruin_pillar(name, seed):
    reset()
    r = random.Random(seed)
    h = r.uniform(1.2, 2.6)
    cyl("stone", (0, 0, h / 2), 0.32, h, verts=10, bevel=0.03)
    box("stone", (0, 0, 0.1), (0.9, 0.9, 0.2), bevel=0.03)
    box("stone", (0.6, 0.3, 0.15), (0.5, 0.35, 0.3), rot=(10, 20, 35), bevel=0.04)
    ico("moss", (0, 0, h), 0.3, scale=(1.2, 1.2, 0.35), noise=0.4, seed=seed)
    save(name)


def hut(name):
    """La Cabaña de Raíces (Santuario): troncos, tejado de tablas, puerta y una ventana cálida."""
    reset()
    for i in range(7):
        z = 0.22 + i * 0.4
        for y in (-1.6, 1.6):
            cyl("bark", (0, y, z), 0.2, 4.6, rot=(0, 90, 0), verts=10)
        for x in (-2.1, 2.1):
            cyl("bark", (x, 0, z + 0.2), 0.2, 3.6, rot=(90, 0, 0), verts=10)
    for s in (-1, 1):
        box("wood__4a3220", (0, s * 1.15, 3.35), (5.2, 2.6, 0.12), rot=(s * 32, 0, 0), bevel=0.02)
    box("wood__3a2618", (0, -1.72, 1.05), (0.9, 0.1, 1.9))
    box("crystal__ffb04a__emit", (1.3, -1.72, 1.6), (0.6, 0.08, 0.5))
    for i in range(4):
        a = i / 4 * math.tau
        cone("bark", (math.cos(a) * 2.4, math.sin(a) * 1.9, 0.3), 0.25, 0.05, 1.2, rot=(60 * math.sin(a), -60 * math.cos(a), 0))
    ico("moss", (0, -1.0, 4.0), 0.8, scale=(2.5, 1, 0.3), noise=0.4, seed=12)
    cyl("stone", (-1.6, 1.4, 4.2), 0.25, 1.5, verts=8)                                          # chimenea
    save(name)


def lantern_post(name):
    reset()
    cyl("wood__3a2618", (0, 0, 1.1), 0.06, 2.2, verts=8)
    box("wood__3a2618", (0.25, 0, 2.1), (0.55, 0.06, 0.06))
    box("steel__2a2420", (0.45, 0, 1.85), (0.18, 0.18, 0.28))
    sphere("crystal__ffb04a__emit", (0.45, 0, 1.85), 0.07)
    save(name)


ALL = {
    "arbol_1": lambda: tree("arbol_1", 1, 4.2, 0.3, 4, 1.0),
    "arbol_2": lambda: tree("arbol_2", 2, 5.0, 0.34, 5, 1.1, 0.4),
    "arbol_3": lambda: tree("arbol_3", 3, 3.4, 0.25, 3, 0.9, -0.3),
    "arbol_muerto": lambda: dead_tree("arbol_muerto", 4, 3.2),
    "roca_1": lambda: rock("roca_1", 1, 0.7),
    "roca_2": lambda: rock("roca_2", 2, 0.5, 0.9),
    "roca_3": lambda: rock("roca_3", 3, 1.0, 0.45),
    "tocon": lambda: stump("tocon"),
    "tronco": lambda: log("tronco"),
    "setas": lambda: mushrooms("setas"),
    "helecho_1": lambda: fern("helecho_1", 1),
    "helecho_2": lambda: fern("helecho_2", 2),
    "hierba_1": lambda: grass("hierba_1", 1),
    "hierba_2": lambda: grass("hierba_2", 2),
    "cristales_1": lambda: crystals("cristales_1", 1, 4),
    "cristales_2": lambda: crystals("cristales_2", 2, 7),
    "piedra_runica": lambda: rune_stone("piedra_runica"),
    "cofre": lambda: chest("cofre"),
    "ruina_1": lambda: ruin_pillar("ruina_1", 1),
    "ruina_2": lambda: ruin_pillar("ruina_2", 2),
    "cabana": lambda: hut("cabana"),
    "farol": lambda: lantern_post("farol"),
}

if __name__ == "__main__":
    for name in (sys.argv[1:] or list(ALL)):
        ALL[name]()
