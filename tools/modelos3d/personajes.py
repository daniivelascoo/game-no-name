"""Personajes 3D con esqueleto y animaciones (D-046): los cinco Portadores, las tres formas de cada criatura del
Bosque y El Rey Ciervo. Salida: src/Game/art/models/<id>.glb con las acciones idle, walk, attack, cast, hurt y
death (las de bucle acaban en «_loop»).

Uso: /opt/bpyenv/bin/python tools/modelos3d/personajes.py [id ...]
"""
import os
import sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *  # noqa: F401,F403

OUT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", "src", "Game", "art", "models"))
VOID = "crystal__8a4ad8__emit"
VOID_BRIGHT = "crystal__c8a0ff__emit"


# ======================================================================= bípedo

def biped(name, h=1.75, torso="cloth", arms=None, legs=None, boots="leather__2a2018", hands="skin",
          chest=(0.17, 0.11), hips=(0.14, 0.1), limb=0.055, heavy=1.0):
    k = h / 1.75
    arms = arms or torso
    legs = legs or torso
    b = Body(name)
    b.joint("pelvis", (0, 0, 0.95 * k), (hips[0] * heavy, hips[1] * heavy))
    b.joint("chest", (0, 0, 1.33 * k), (chest[0] * heavy, chest[1] * heavy))
    b.joint("neck", (0, 0, 1.5 * k), 0.06 * heavy)
    b.joint("head_top", (0, 0, 1.6 * k), 0.05)
    b.joint("shoulder.L", (0.2 * k * heavy, 0, 1.43 * k), 0.07 * heavy)
    b.joint("elbow.L", (0.27 * k * heavy, 0.02, 1.17 * k), limb * heavy)
    b.joint("wrist.L", (0.3 * k * heavy, -0.03, 0.93 * k), limb * 0.8 * heavy)
    b.joint("hand.L", (0.31 * k * heavy, -0.05, 0.84 * k), 0.045)
    b.joint("hip.L", (0.1 * k * heavy, 0, 0.9 * k), 0.085 * heavy)
    b.joint("knee.L", (0.11 * k * heavy, -0.02, 0.5 * k), 0.06 * heavy)
    b.joint("ankle.L", (0.11 * k * heavy, 0.02, 0.09 * k), 0.05 * heavy)
    b.joint("toe.L", (0.11 * k * heavy, -0.13 * k, 0.03 * k), 0.045 * heavy)
    b.bone("hips", "pelvis", "chest", None, torso)
    b.bone("head", "neck", "head_top", "hips", hands)
    b.bone("clavicle.L", "chest", "shoulder.L", "hips", torso)
    b.bone("upperarm.L", "shoulder.L", "elbow.L", "clavicle.L", arms)
    b.bone("forearm.L", "elbow.L", "wrist.L", "upperarm.L", arms)
    b.bone("hand.L", "wrist.L", "hand.L", "forearm.L", hands)
    b.bone("pelvis.L", "pelvis", "hip.L", "hips", legs)
    b.bone("thigh.L", "hip.L", "knee.L", "pelvis.L", legs)
    b.bone("shin.L", "knee.L", "ankle.L", "thigh.L", legs)
    b.bone("foot.L", "ankle.L", "toe.L", "shin.L", boots)
    b.bone("neck", "chest", "neck", "hips", torso)
    b.mirror()
    b.k = k
    return b


def biped_anims(ao, weapon_arm="R"):
    a = weapon_arm
    o = "L" if a == "R" else "R"
    X = (1, 0, 0)
    c = Clip(ao, "idle", 48)
    c.bob("hips", 0.012, cycles=1)
    c.wave("neck", 2, cycles=1).wave("upperarm.L", 3, 0.25).wave("upperarm.R", 3, 0.75)
    c = Clip(ao, "walk", 20)
    for side, ph in (("L", 0.0), ("R", 0.5)):
        c.wave(f"thigh.{side}", 26, ph)
        c.rot(f"shin.{side}", [(1 + 20 * ((ph + 0.25) % 1), 30), (1 + 20 * ((ph + 0.75) % 1), 2)])
        c.wave(f"upperarm.{side}", 18, ph + 0.5)
    c.bob("hips", 0.025, 0.25, cycles=2)
    c.wave("hips", 4, 0.0, axis=(0, 0, 1))
    c = Clip(ao, "attack", 14, loop=False)
    c.rot(f"upperarm.{a}", [(1, 0), (5, 120), (9, -50), (15, 0)])
    c.rot(f"forearm.{a}", [(1, 0), (5, 60), (9, -10), (15, 0)])
    c.rot("hips", [(1, 0), (5, -14), (9, 18), (15, 0)], (0, 0, 1))
    c.rot(f"thigh.{o}", [(1, 0), (7, -20), (15, 0)])
    c = Clip(ao, "cast", 16, loop=False)
    for s in ("L", "R"):
        c.rot(f"upperarm.{s}", [(1, 0), (6, -80), (12, -80), (17, 0)])
        c.rot(f"forearm.{s}", [(1, 0), (6, -20), (17, 0)])
    c.rot("hips", [(1, 0), (6, 6), (17, 0)])
    c = Clip(ao, "hurt", 10, loop=False)
    c.rot("hips", [(1, 0), (3, 14), (11, 0)])
    c.rot("neck", [(1, 0), (3, 12), (11, 0)])
    c = Clip(ao, "death", 30, loop=False)
    c.rot("hips", [(1, 0), (12, 30), (22, 85), (31, 85)])
    c.loc("hips", [(1, (0, 0, 0)), (22, (0, 0.3, -0.75)), (31, (0, 0.3, -0.75))])
    for s in ("L", "R"):
        c.rot(f"thigh.{s}", [(1, 0), (22, -40), (31, -40)])
        c.rot(f"upperarm.{s}", [(1, 0), (22, -60), (31, -60)])


def head(b, mat, r=0.115, z=None):
    return b.attach(sphere(mat, (0, 0, z or 1.62 * b.k), r, scale=(0.9, 1.0, 1.08)), "head")


def eyes(b, mat, z, gap=0.04, y=-0.1, r=0.016):
    for x in (-gap, gap):
        b.attach(sphere(mat, (x, y, z), r, seg=8), "head")


def save(ao, name):
    os.makedirs(OUT, exist_ok=True)
    export(ao, os.path.join(OUT, f"{name}.glb"))
    print("modelo", name)


# ======================================================================= Portadores

def aegis():
    reset()
    steel, dark, gold = "steel__a8b4c8", "steel__4a5468", "gold__d8b060"
    b = biped("aegis", 1.78, torso=steel, arms=steel, legs=dark, boots=dark, hands=dark, heavy=1.18)
    k = b.k
    head(b, steel, 0.13)                                          # yelmo cerrado
    b.attach(box("crystal__6ae8ff__emit", (0, -0.12, 1.63 * k), (0.12, 0.02, 0.018)), "head")  # visera
    b.attach(box(gold, (0, 0.0, 1.77 * k), (0.03, 0.24, 0.08), bevel=0.01), "head")          # cresta
    for x in (-1, 1):
        b.attach(sphere(steel, (0.27 * x * 1.18, 0, 1.46 * k), 0.12, scale=(1.1, 1, 0.75)), f"clavicle.{'L' if x > 0 else 'R'}")
        b.attach(torus(gold, (0.27 * x * 1.18, 0, 1.44 * k), 0.11, 0.015, rot=(0, 90 * x, 0), scale=(1, 1, 0.8)), f"clavicle.{'L' if x > 0 else 'R'}")
    b.attach(box(steel, (0, -0.05, 1.3 * k), (0.42, 0.16, 0.36), bevel=0.04), "hips")          # peto
    b.attach(box(gold, (0, -0.135, 1.34 * k), (0.06, 0.02, 0.22)), "hips")
    for i, x in enumerate((-0.13, 0, 0.13)):                                                   # faldar
        b.attach(box(dark, (x, -0.03, 0.85 * k), (0.12, 0.2, 0.22), rot=(8, 0, 0), bevel=0.01), "hips")
    cape = plane_strip("cloth__24306a", [(0, 0.16, 1.45 * k), (0, 0.24, 1.0 * k), (0, 0.3, 0.35 * k)], 0.42)
    b.attach(cape, "neck")
    # Escudo estelar en el brazo izquierdo.
    sx = 0.42
    b.attach(cyl("steel__22285a", (sx, -0.08, 1.02 * k), 0.26, 0.05, rot=(90, 0, 0), verts=24, bevel=0.01), "forearm.L")
    b.attach(torus(gold, (sx, -0.11, 1.02 * k), 0.25, 0.02, rot=(90, 0, 0)), "forearm.L")
    b.attach(crystal("crystal__6ae8ff__emit", (sx, -0.12, 1.02 * k), 0.16, 0.05, rot=(90, 0, 0)), "forearm.L")
    # Espada en la mano derecha, apuntando hacia delante y arriba.
    hx = -0.37
    b.attach(box("steel__d0d8e8", (hx, -0.42, 0.92 * k), (0.035, 0.75, 0.012), rot=(-20, 0, 0)), "hand.R")
    b.attach(box(gold, (hx, -0.06, 0.86 * k), (0.2, 0.03, 0.03)), "hand.R")
    b.attach(cyl("leather__3a2418", (hx, 0.0, 0.85 * k), 0.018, 0.14, rot=(70, 0, 0)), "hand.R")
    ao, _ = b.build()
    biped_anims(ao)
    save(ao, "aegis")


def selene():
    reset()
    robe, trim = "cloth__2a3c8a", "gold__c8d0ff"
    b = biped("selene", 1.68, torso=robe, arms=robe, legs=robe, boots=robe, hands="skin", chest=(0.14, 0.09))
    k = b.k
    head(b, "skin", 0.1)
    b.attach(sphere("cloth__d8dcf0", (0, 0.03, 1.66 * k), 0.115, scale=(1, 1.05, 0.9)), "head")   # pelo plateado
    b.attach(box("cloth__d8dcf0", (0, 0.07, 1.42 * k), (0.16, 0.06, 0.3)), "head")                 # melena
    eyes(b, "crystal__9ae0ff__emit", 1.63 * k, gap=0.035, y=-0.095)
    b.attach(cone(robe, (0, 0, 0.55 * k), 0.36, 0.16, 0.9 * k, verts=16), "hips")                 # falda de túnica
    b.attach(torus(trim, (0, 0, 0.12 * k), 0.34, 0.015), "hips")
    b.attach(torus(trim, (0, 0, 1.08 * k), 0.15, 0.015), "hips")
    # Báculo con cristal en la mano derecha.
    b.attach(cyl("wood__5a4a7a", (-0.31, -0.06, 0.95 * k), 0.022, 1.7, verts=8), "hand.R")
    b.attach(crystal("crystal__6ae8ff__emit", (-0.31, -0.06, 1.8 * k), 0.26, 0.06), "hand.R")
    b.attach(torus(trim, (-0.31, -0.06, 1.76 * k), 0.07, 0.012, rot=(90, 0, 0)), "hand.R")
    # Cristales que flotan a su alrededor.
    for x, z in ((0.38, 1.55), (-0.1, 1.95), (0.25, 1.15)):
        b.attach(crystal("crystal__9ae0ff__emit", (x, 0.15, z * k), 0.14, 0.035, rot=(15, 20, 0)), "neck")
    ao, _ = b.build()
    biped_anims(ao)
    save(ao, "selene")


def hollow():
    reset()
    cloak = "cloth__1e1428"
    b = biped("hollow", 1.8, torso=cloak, arms=cloak, legs=cloak, boots=cloak, hands="chitin__2a2438", chest=(0.16, 0.11))
    k = b.k
    head(b, "chitin__0e0a14", 0.11)
    b.attach(sphere(cloak, (0, 0.025, 1.65 * k), 0.15, scale=(1, 1.1, 1.15)), "head")              # capucha
    b.attach(cone(cloak, (0, 0.06, 1.86 * k), 0.08, 0.0, 0.2, rot=(20, 0, 0)), "head")
    eyes(b, VOID_BRIGHT, 1.62 * k, gap=0.04, y=-0.11, r=0.02)
    b.attach(cone(cloak, (0, 0.04, 0.6 * k), 0.42, 0.18, 1.1 * k, verts=18), "hips")               # capa hasta el suelo
    for x in (-1, 1):                                                                              # jirones
        b.attach(cone(cloak, (0.3 * x, 0.1, 0.12 * k), 0.06, 0.0, 0.25, rot=(180, 0, 0)), "hips")
    b.attach(torus(VOID, (0, 0, 1.15 * k), 0.17, 0.012), "hips")
    # Orbe del Vacío flotando sobre la mano izquierda.
    b.attach(sphere("crystal__2a1a48", (0.34, -0.12, 0.98 * k), 0.09), "hand.L")
    b.attach(sphere(VOID_BRIGHT, (0.34, -0.12, 0.98 * k), 0.055), "hand.L")
    for i in range(3):
        b.attach(crystal(VOID, (0.34 + 0.12 * math.cos(i * 2.1), -0.12, 0.98 * k + 0.12 * math.sin(i * 2.1)), 0.07, 0.02, rot=(0, i * 60, 0)), "hand.L")
    ao, _ = b.build()
    biped_anims(ao, weapon_arm="L")
    save(ao, "hollow")


def wren():
    reset()
    leather, green = "leather__7a5232", "cloth__2e4a34"
    b = biped("wren", 1.7, torso=leather, arms=green, legs=leather, boots="leather__2a1c12", hands="skin", chest=(0.14, 0.095))
    k = b.k
    head(b, "skin", 0.1)
    b.attach(sphere("leather__c87a3a", (0, 0.035, 1.65 * k), 0.11, scale=(1, 1.05, 0.95)), "head")  # pelo cobrizo
    b.attach(cone(green, (0, 0.05, 1.66 * k), 0.15, 0.05, 0.22, rot=(-15, 0, 0)), "head")           # capucha
    b.attach(plane_strip(green, [(0, -0.05, 1.47 * k), (0.12, 0.12, 1.4 * k), (0.25, 0.32, 1.32 * k)], 0.09), "neck")  # bufanda
    b.attach(cyl("leather__3a2416", (0.08, 0.15, 1.3 * k), 0.06, 0.55, rot=(-15, 20, 0)), "hips")   # carcaj
    for i in range(4):
        b.attach(cyl("wood__c0a070", (0.08 + i * 0.02, 0.18, 1.62 * k), 0.006, 0.3, rot=(-15, 20, 0)), "hips")
    # Arco en la mano izquierda: segmentos curvados.
    pts = [(0.34, -0.1, (0.95 + 0.55 * math.sin(t)) * k) for t in [i / 8 * math.pi - math.pi / 2 for i in range(9)]]
    for i in range(8):
        p0, p1 = Vector(pts[i]), Vector(pts[i + 1])
        mid = (p0 + p1) / 2 + Vector((0, -0.12 * math.cos((i + 0.5) / 8 * math.pi - math.pi / 2), 0))
        d = (p1 - p0).length
        b.attach(cyl("wood__6a4024", mid, 0.018, d * 1.05, rot=(0, 0, 0), verts=6), "hand.L")
    b.attach(cyl("cloth__e0e0e0", (0.34, -0.1, 0.95 * k), 0.003, 1.08 * k, verts=4), "hand.L")         # cuerda
    ao, _ = b.build()
    biped_anims(ao, weapon_arm="L")
    save(ao, "wren")


def ash():
    reset()
    coat, tunic = "leather__4a2e1e", "cloth__5a2a1e"
    b = biped("ash", 1.66, torso=tunic, arms=coat, legs=coat, boots="leather__1e140e", hands="skin", chest=(0.15, 0.1))
    k = b.k
    head(b, "skin", 0.1)
    b.attach(sphere("cloth__1a1210", (0, 0.03, 1.66 * k), 0.11), "head")                             # pelo oscuro
    b.attach(cyl("leather__2a1a12", (0, 0, 1.74 * k), 0.24, 0.02, verts=20), "head")                 # sombrero
    b.attach(cone("leather__2a1a12", (0, 0, 1.84 * k), 0.12, 0.06, 0.18, verts=14), "head")
    b.attach(cone(coat, (0, 0.02, 0.62 * k), 0.3, 0.16, 0.7 * k, verts=14), "hips")                  # faldón del abrigo
    for x, z in ((0.08, 1.25), (-0.06, 1.1), (0.1, 0.8), (-0.12, 0.6)):                              # ascuas en la ropa
        b.attach(sphere("crystal__ff8a2a__emit", (x, -0.12, z * k), 0.012, seg=6), "hips")
    # Farol de campaña en la mano izquierda.
    lx, lz = 0.33, 0.68 * k
    b.attach(box("steel__2a2420", (lx, -0.06, lz), (0.14, 0.14, 0.03)), "hand.L")
    b.attach(box("steel__2a2420", (lx, -0.06, lz + 0.2), (0.14, 0.14, 0.03)), "hand.L")
    for dx, dy in ((-0.06, -0.06), (0.06, -0.06), (-0.06, 0.06), (0.06, 0.06)):
        b.attach(cyl("steel__2a2420", (lx + dx, -0.06 + dy, lz + 0.1), 0.01, 0.2, verts=6), "hand.L")
    b.attach(sphere("crystal__ffb04a__emit", (lx, -0.06, lz + 0.1), 0.055), "hand.L")
    b.attach(torus("steel__2a2420", (lx, -0.06, lz + 0.26), 0.04, 0.008, rot=(90, 0, 0)), "hand.L")
    # Bastón corto en la derecha.
    b.attach(cyl("wood__4a3020", (-0.3, -0.05, 0.85 * k), 0.02, 1.1, verts=8), "hand.R")
    ao, _ = b.build()
    biped_anims(ao, weapon_arm="R")
    save(ao, "ash")


# ======================================================================= criaturas

def quadruped(name, length, height, body=(0.25, 0.3), fur="fur", legs=None, neck_up=0.15, head_r=0.16):
    """Cuadrúpedo mirando a -Y: cadera atrás (+Y), pecho delante (-Y)."""
    legs = legs or fur
    L, H = length, height
    b = Body(name)
    b.joint("hip", (0, L * 0.4, H), body)
    b.joint("chest", (0, -L * 0.3, H * 1.05), (body[0] * 1.1, body[1] * 1.1))
    b.joint("neck", (0, -L * 0.5, H * (1.05 + neck_up)), body[0] * 0.55)
    b.joint("head", (0, -L * 0.68, H * (1.0 + neck_up)), head_r)
    b.joint("snout", (0, -L * 0.85, H * (0.9 + neck_up)), head_r * 0.55)
    b.joint("tail", (0, L * 0.62, H * 1.05), 0.05)
    b.joint("shoulder.L", (body[0] * 0.7, -L * 0.3, H * 0.85), body[0] * 0.45)
    b.joint("elbow.L", (body[0] * 0.75, -L * 0.32, H * 0.45), body[0] * 0.28)
    b.joint("paw.L", (body[0] * 0.75, -L * 0.34, 0.04), body[0] * 0.22)
    b.joint("haunch.L", (body[0] * 0.7, L * 0.4, H * 0.85), body[0] * 0.55)
    b.joint("hock.L", (body[0] * 0.75, L * 0.46, H * 0.4), body[0] * 0.26)
    b.joint("hpaw.L", (body[0] * 0.75, L * 0.42, 0.04), body[0] * 0.22)
    b.bone("hips", "hip", "chest", None, fur)
    b.bone("neck", "chest", "neck", "hips", fur)
    b.bone("head", "neck", "head", "neck", fur)
    b.bone("snout", "head", "snout", "head", fur)
    b.bone("tail", "hip", "tail", "hips", fur)
    b.bone("frontup.L", "shoulder.L", "elbow.L", "hips", legs)
    b.bone("frontlow.L", "elbow.L", "paw.L", "frontup.L", legs)
    b.bone("backup.L", "haunch.L", "hock.L", "hips", legs)
    b.bone("backlow.L", "hock.L", "hpaw.L", "backup.L", legs)
    b.bone("shoulder.L", "chest", "shoulder.L", "hips", fur)
    b.bone("haunch.L", "hip", "haunch.L", "hips", fur)
    b.mirror()
    return b


def quad_anims(ao, stride=24):
    c = Clip(ao, "idle", 48)
    c.bob("hips", 0.01, cycles=1).wave("neck", 3, cycles=1).wave("tail", 8, cycles=2, axis=(0, 0, 1))
    c = Clip(ao, "walk", 18)
    for bone, ph in (("frontup.L", 0), ("backup.R", 0), ("frontup.R", 0.5), ("backup.L", 0.5)):
        c.wave(bone, stride, ph)
    c.bob("hips", 0.02, 0.25, cycles=2).wave("neck", 4, 0.25, cycles=2)
    c = Clip(ao, "attack", 14, loop=False)
    c.rot("neck", [(1, 0), (5, 25), (9, -20), (15, 0)])
    c.loc("hips", [(1, (0, 0, 0)), (5, (0, 0.1, 0)), (9, (0, -0.25, 0)), (15, (0, 0, 0))])
    c = Clip(ao, "cast", 16, loop=False)
    c.rot("neck", [(1, 0), (6, -30), (12, -30), (17, 0)])
    c = Clip(ao, "hurt", 10, loop=False)
    c.rot("hips", [(1, 0), (3, -8), (11, 0)])
    c = Clip(ao, "death", 30, loop=False)
    c.rot("hips", [(1, 0), (20, 85), (31, 85)], (0, 1, 0))
    c.loc("hips", [(1, (0, 0, 0)), (20, (0, 0, -0.3)), (31, (0, 0, -0.3))])


def hexapod_anims(ao):
    c = Clip(ao, "idle", 48)
    c.bob("hips", 0.006, cycles=1).wave("head", 4, cycles=2, axis=(0, 0, 1))
    c = Clip(ao, "walk", 12)
    for i, side in enumerate(("L", "R")):
        for j in range(3):
            c.wave(f"leg{j}.{side}", 22, ((i + j) % 2) * 0.5, axis=(0, 0, 1))
    c = Clip(ao, "attack", 12, loop=False)
    c.rot("head", [(1, 0), (4, -20), (8, 15), (13, 0)])
    c.loc("hips", [(1, (0, 0, 0)), (6, (0, -0.15, 0)), (13, (0, 0, 0))])
    c = Clip(ao, "cast", 12, loop=False).rot("head", [(1, 0), (6, -15), (13, 0)])
    c = Clip(ao, "hurt", 8, loop=False).rot("hips", [(1, 0), (3, 10), (9, 0)])
    c = Clip(ao, "death", 24, loop=False).rot("hips", [(1, 0), (14, 180), (25, 180)], (0, 1, 0))


def wisp(stage):
    """Fatuo: llama fría con núcleo; la forma 2 tiene boca, la 3 es un núcleo negro con un ojo y esquirlas."""
    reset()
    s = (0.55, 0.7, 0.85)[stage]
    b = Body(f"fatuo_{stage + 1}")
    core = VOID_BRIGHT if stage < 2 else "chitin__0e0818"
    b.joint("base", (0, 0, 0.35 * s), 0.05)
    b.joint("core", (0, 0, 0.6 * s), 0.16 * s)
    b.joint("flame", (0, 0, 0.95 * s), 0.09 * s)
    b.joint("tip", (0, 0, 1.25 * s), 0.02)
    for i, a in enumerate((0, 120, 240)):
        r = math.radians(a)
        b.joint(f"t{i}", (0.25 * s * math.cos(r), 0.25 * s * math.sin(r), 0.25 * s), 0.03)
        b.bone(f"tendril{i}", "core", f"t{i}", "core", VOID)
    b.bone("hips", "base", "core", None, VOID)
    b.bone("core", "core", "flame", "hips", core)
    b.bone("flame", "flame", "tip", "core", VOID)
    b.attach(sphere(VOID_BRIGHT if stage < 2 else "chitin__000000", (0, 0, 0.6 * s), 0.12 * s), "core")
    if stage == 1:
        b.attach(box("chitin__0a0010", (0, -0.15 * s, 0.55 * s), (0.14 * s, 0.03, 0.05 * s)), "core")
        for x in (-0.04, 0, 0.04):
            b.attach(cone("bone__f0e8ff", (x * s, -0.16 * s, 0.58 * s), 0.012, 0, 0.04, rot=(180, 0, 0)), "core")
    if stage == 2:
        b.attach(sphere(VOID_BRIGHT, (0, -0.13 * s, 0.62 * s), 0.06 * s), "core")
        b.attach(sphere("chitin__000000", (0, -0.17 * s, 0.62 * s), 0.025 * s), "core")
    for i in range(stage * 3):
        a = i / max(1, stage * 3) * math.tau
        b.attach(crystal(VOID, (0.38 * s * math.cos(a), 0.38 * s * math.sin(a), (0.6 + 0.2 * math.sin(a * 2)) * s), 0.14 * s, 0.03, rot=(20, 0, math.degrees(a))), "core")
    ao, _ = b.build()
    c = Clip(ao, "idle", 36)
    c.bob("hips", 0.06, cycles=1).wave("flame", 10, cycles=2).wave("core", 8, cycles=1, axis=(0, 0, 1))
    for i in range(3):
        c.wave(f"tendril{i}", 15, i / 3)
    c = Clip(ao, "walk", 24)
    c.bob("hips", 0.08, cycles=2).wave("flame", 14, cycles=3)
    c = Clip(ao, "attack", 12, loop=False).rot("core", [(1, 0), (6, 25), (13, 0)])
    Clip(ao, "cast", 12, loop=False).rot("flame", [(1, 0), (6, 30), (13, 0)])
    Clip(ao, "hurt", 8, loop=False).rot("core", [(1, 0), (3, -20), (9, 0)])
    c = Clip(ao, "death", 20, loop=False)
    c.loc("hips", [(1, (0, 0, 0)), (20, (0, 0, -0.5))])
    save(ao, f"fatuo_{stage + 1}")


def beetle(stage):
    reset()
    s = (0.75, 0.95, 1.15)[stage]
    shell = ("chitin__1a1624", "crystal__3a4aa8", "chitin__0a0812")[stage]
    b = Body(f"escarabajo_{stage + 1}")
    b.joint("rear", (0, 0.35 * s, 0.28 * s), (0.26 * s, 0.22 * s))
    b.joint("thorax", (0, -0.1 * s, 0.26 * s), (0.2 * s, 0.17 * s))
    b.joint("head", (0, -0.32 * s, 0.22 * s), 0.11 * s)
    b.bone("hips", "rear", "thorax", None, shell)
    b.bone("head", "thorax", "head", "hips", "chitin__0e0c14")
    for j, y in enumerate((-0.15, 0.05, 0.25)):
        b.joint(f"knee{j}.L", (0.34 * s, (y - 0.05) * s, 0.3 * s), 0.035 * s)
        b.joint(f"foot{j}.L", (0.48 * s, (y - 0.1) * s, 0.02), 0.025 * s)
        b.joint(f"base{j}.L", (0.12 * s, y * s, 0.22 * s), 0.05 * s)
        b.bone(f"legbase{j}.L", "thorax" if j == 0 else "rear", f"base{j}.L", "hips", "chitin__0e0c14")
        b.bone(f"leg{j}.L", f"base{j}.L", f"knee{j}.L", f"legbase{j}.L", "chitin__0e0c14")
        b.bone(f"foot{j}.L", f"knee{j}.L", f"foot{j}.L", f"leg{j}.L", "chitin__0e0c14")
    b.mirror()
    b.attach(sphere(shell, (0, 0.18 * s, 0.38 * s), 0.3 * s, scale=(0.95, 1.3, 0.6)), "hips")     # élitros
    b.attach(box("chitin__000000", (0, 0.18 * s, 0.56 * s), (0.008, 0.6 * s, 0.01)), "hips")
    b.attach(cone(VOID if stage else "chitin__2a2438", (0, -0.42 * s, 0.32 * s), 0.04 * s, 0, 0.25 * s, rot=(-60, 0, 0)), "head")
    eyes(b, VOID_BRIGHT, 0.26 * s, gap=0.06 * s, y=-0.4 * s, r=0.02 * s)
    for i in range(stage * 3 + (1 if stage else 0)):
        x = (i % 3 - 1) * 0.12 * s
        y = (0.05 + (i // 3) * 0.2) * s
        b.attach(crystal(VOID if stage < 2 else VOID_BRIGHT, (x, y, 0.5 * s), 0.18 * s, 0.035 * s, rot=(10 * (i % 3 - 1), 0, 0)), "hips")
    if stage == 2:
        for x in (-1, 1):
            b.attach(cone("bone__e8dcc0", (0.08 * x * s, -0.46 * s, 0.18 * s), 0.025 * s, 0, 0.2 * s, rot=(90, 0, -30 * x)), "head")
    ao, _ = b.build()
    hexapod_anims(ao)
    save(ao, f"escarabajo_{stage + 1}")


def bark(stage):
    reset()
    h = (1.35, 1.55, 1.8)[stage]
    b = biped(f"corteza_{stage + 1}", h, torso="bark", arms="bark", legs="bark", boots="bark", hands="bark",
              chest=(0.2, 0.15), hips=(0.17, 0.13), limb=0.07, heavy=1.1)
    k = b.k
    head(b, "bark", 0.14)
    eyes(b, VOID_BRIGHT if stage else "crystal__ffd34d__emit", 1.63 * k, gap=0.05, y=-0.12, r=0.022)
    b.attach(box("chitin__0a0806", (0, -0.13, 1.54 * k), (0.12, 0.02, 0.03)), "head")              # boca hueca
    for i in range(2 + stage * 2):                                                                 # ramas
        a = (i / (2 + stage * 2) - 0.5) * 140
        b.attach(cone("bark", (0.12 * math.sin(math.radians(a)), 0.02, 1.85 * k), 0.04, 0.0, 0.4 + 0.1 * stage, rot=(0, a * 0.6, 0)), "head")
    b.attach(ico("moss", (0.12, 0.02, 1.48 * k), 0.12, scale=(1.4, 1, 0.5), noise=0.4, seed=stage), "hips")
    # Escudo de madera en el brazo izquierdo.
    plank = "wood__5a4028"
    for i in range(4):
        b.attach(box(plank, (0.45, -0.12, (0.85 + i * 0.13) * k), (0.36, 0.06, 0.12), rot=(0, 0, 3 * (i % 2)), bevel=0.01), "forearm.L")
    if stage >= 1:
        for z in (0.9, 1.2):
            for x in (0.33, 0.57):
                b.attach(cone("bone__e8dcc0", (x, -0.18, z * k), 0.02, 0, 0.1, rot=(90, 0, 0)), "forearm.L")
    if stage >= 1:
        for i in range(stage * 2):
            b.attach(crystal(VOID, (-0.1 + i * 0.1, 0.12, (1.5 + 0.1 * i) * k), 0.22, 0.04, rot=(-25, 0, 10 * i)), "hips")
    ao, _ = b.build()
    biped_anims(ao, weapon_arm="R")
    save(ao, f"corteza_{stage + 1}")


def boar(stage):
    reset()
    s = (1.0, 1.15, 1.3)[stage]
    fur = ("fur__4a3626", "fur__3e3848", "fur__1e1424")[stage]
    b = quadruped(f"jabali_{stage + 1}", 1.4 * s, 0.6 * s, body=(0.28 * s, 0.32 * s), fur=fur, neck_up=0.02, head_r=0.17 * s)
    for x in (-1, 1):                                                                              # colmillos
        tusk = "bone__e8dcc0" if stage < 2 else VOID_BRIGHT
        b.attach(cone(tusk, (0.09 * x * s, -1.22 * s, 0.55 * s), 0.03 * s, 0.0, 0.28 * s * (1 + stage * 0.4), rot=(-60, 0, 20 * x)), "snout")
    eyes(b, VOID_BRIGHT, 0.68 * s, gap=0.1 * s, y=-0.98 * s, r=0.025 * s)
    spikes = "bone__a89a80" if stage == 0 else VOID
    for i in range(5 + stage * 2):                                                                 # lomo
        y = (-0.35 + i * (0.85 / (5 + stage * 2))) * s
        b.attach(cone(spikes, (0, y, 0.92 * s), 0.05 * s, 0.0, (0.25 + 0.1 * stage) * s, rot=(15, 0, 0)), "hips")
    if stage == 2:
        for y in (-0.2, 0.1, 0.3):
            for x in (-1, 1):
                b.attach(box("crystal__c8a0ff__emit", (0.25 * x * s, y * s, 0.62 * s), (0.02, 0.18, 0.01)), "hips")
    ao, _ = b.build()
    quad_anims(ao, 28)
    save(ao, f"jabali_{stage + 1}")


def owl(stage):
    reset()
    s = (0.85, 1.0, 1.25)[stage]
    feathers = ("feathers__4a4038", "feathers__3a3a52", "feathers__22203a")[stage]
    rune = "crystal__3ce0ff__emit"
    b = Body(f"buho_{stage + 1}")
    b.joint("base", (0, 0, 0.45 * s), (0.2 * s, 0.17 * s))
    b.joint("chest", (0, -0.02, 0.8 * s), (0.22 * s, 0.18 * s))
    b.joint("head", (0, -0.03, 1.12 * s), 0.17 * s)
    b.joint("crown", (0, -0.03, 1.28 * s), 0.08 * s)
    b.joint("wing.L", (0.22 * s, 0.05, 0.95 * s), (0.06 * s, 0.03))
    b.joint("wingmid.L", (0.6 * s, 0.1, 0.9 * s), (0.12 * s, 0.025))
    b.joint("wingtip.L", (0.95 * s, 0.15, 0.7 * s), (0.08 * s, 0.02))
    b.joint("talon.L", (0.08 * s, -0.05, 0.05), 0.035 * s)
    b.joint("leg.L", (0.08 * s, 0, 0.35 * s), 0.05 * s)
    b.bone("hips", "base", "chest", None, feathers)
    b.bone("head", "chest", "head", "hips", feathers)
    b.bone("crown", "head", "crown", "head", feathers)
    b.bone("wing.L", "wing.L", "wingmid.L", "hips", feathers)
    b.bone("wingtip.L", "wingmid.L", "wingtip.L", "wing.L", feathers)
    b.bone("shoulder.L", "chest", "wing.L", "hips", feathers)
    b.bone("leg.L", "leg.L", "talon.L", "hips", "chitin__2a2418")
    b.bone("hip.L", "base", "leg.L", "hips", feathers)
    b.mirror()
    for x in (-1, 1):
        b.attach(sphere("crystal__ffd34d__emit", (0.07 * x * s, -0.16 * s, 1.13 * s), 0.05 * s), "head")
        b.attach(sphere("chitin__000000", (0.07 * x * s, -0.2 * s, 1.13 * s), 0.022 * s), "head")
        b.attach(cone(feathers, (0.1 * x * s, 0.0, 1.32 * s), 0.05 * s, 0, 0.18 * s * (1 + stage * 0.5), rot=(0, 20 * x, 0)), "crown")
        for i in range(2 + stage):
            b.attach(box(rune, ((0.35 + i * 0.18) * x * s, 0.05, (0.93 - i * 0.05) * s), (0.06 * s, 0.01, 0.015), rot=(0, 0, 45)), f"wing.{'L' if x > 0 else 'R'}")
    b.attach(cone("bone__c8a040", (0, -0.2 * s, 1.07 * s), 0.025 * s, 0, 0.06 * s, rot=(100, 0, 0)), "head")
    if stage >= 1:
        b.attach(crystal(rune, (0, -0.18 * s, 0.85 * s), 0.12 * s, 0.03, rot=(90, 0, 0)), "hips")
    if stage == 2:
        for i in range(5):
            a = -50 + i * 25
            b.attach(crystal(rune, (0.08 * math.sin(math.radians(a)), -0.02, 1.32 * s), 0.12 * s, 0.025, rot=(0, a, 0)), "crown")
    ao, _ = b.build()
    c = Clip(ao, "idle", 36)
    c.bob("hips", 0.05, cycles=1)
    for sd, sign in (("L", 1), ("R", -1)):
        c.wave(f"wing.{sd}", 18, axis=(0, sign, 0), cycles=2)
    c.wave("head", 10, cycles=1, axis=(0, 0, 1))
    c = Clip(ao, "walk", 16)
    c.bob("hips", 0.06, cycles=2)
    for sd, sign in (("L", 1), ("R", -1)):
        c.wave(f"wing.{sd}", 35, axis=(0, sign, 0), cycles=2)
    c = Clip(ao, "attack", 12, loop=False)
    for sd, sign in (("L", 1), ("R", -1)):
        c.rot(f"wing.{sd}", [(1, 0), (5, 50), (9, -30), (13, 0)], (0, sign, 0))
    c = Clip(ao, "cast", 16, loop=False)
    for sd, sign in (("L", 1), ("R", -1)):
        c.rot(f"wing.{sd}", [(1, 0), (6, 60), (12, 60), (17, 0)], (0, sign, 0))
    Clip(ao, "hurt", 8, loop=False).rot("hips", [(1, 0), (3, 12), (9, 0)])
    c = Clip(ao, "death", 24, loop=False)
    c.rot("hips", [(1, 0), (16, 80), (25, 80)])
    c.loc("hips", [(1, (0, 0, 0)), (16, (0, 0, -0.4)), (25, (0, 0, -0.4))])
    save(ao, f"buho_{stage + 1}")


def bear(stage):
    reset()
    s = (1.0, 1.15, 1.35)[stage]
    fur = ("fur__3a2c1e", "fur__2e2a36", "fur__140e18")[stage]
    b = quadruped(f"oso_{stage + 1}", 1.6 * s, 0.85 * s, body=(0.42 * s, 0.45 * s), fur=fur, neck_up=0.08, head_r=0.24 * s)
    eyes(b, VOID_BRIGHT if stage else "crystal__e8c0ff__emit", 0.98 * s, gap=0.11 * s, y=-1.32 * s, r=0.028 * s)
    for x in (-1, 1):
        b.attach(sphere(fur, (0.14 * x * s, -1.06 * s, 1.18 * s), 0.07 * s), "head")                # orejas
    back = ("moss", "crystal__6a4ac8", "chitin__0a0810")[stage]
    for i in range(6 + stage * 2):                                                                 # lomo
        y = (-0.45 + i * (1.0 / (6 + stage * 2))) * s
        if stage == 0:
            b.attach(ico("moss", (0.1 * ((i % 3) - 1) * s, y, 1.25 * s), 0.18 * s, scale=(1.2, 1, 0.5), noise=0.5, seed=i), "hips")
        else:
            b.attach(crystal(VOID if stage == 1 else VOID_BRIGHT, (0.12 * ((i % 3) - 1) * s, y, 1.15 * s), 0.35 * s, 0.07 * s, rot=(10, 15 * ((i % 3) - 1), 0)), "hips")
    if stage == 2:
        b.attach(box(VOID_BRIGHT, (0, -0.62 * s, 0.85 * s), (0.04, 0.02, 0.35 * s)), "hips")         # pecho agrietado
        b.attach(box(VOID_BRIGHT, (0.06, -0.62 * s, 0.9 * s), (0.18 * s, 0.02, 0.03)), "hips")
        for x in (-1, 1):
            b.attach(cone(VOID_BRIGHT, (0.12 * x * s, -1.12 * s, 1.25 * s), 0.04 * s, 0, 0.3 * s, rot=(-20, 25 * x, 0)), "head")
    for x in (-1, 1):                                                                              # garras
        for i in range(3):
            b.attach(cone("bone__d8ccb0", ((0.3 * x + (i - 1) * 0.05) * s, -0.62 * s, 0.03), 0.015 * s, 0, 0.09 * s, rot=(100, 0, 0)), f"frontlow.{'L' if x > 0 else 'R'}")
    ao, _ = b.build()
    quad_anims(ao, 18)
    save(ao, f"oso_{stage + 1}")


def stag_king():
    reset()
    s = 2.2
    fur = "fur__2a2420"
    b = quadruped("rey_ciervo", 1.5 * s, 1.0 * s, body=(0.3 * s, 0.34 * s), fur=fur, neck_up=0.55, head_r=0.15 * s)
    # Cráneo de hueso como cara.
    b.attach(sphere("bone__d8ccb0", (0, -0.98 * s, 1.5 * s), 0.13 * s, scale=(0.8, 1.4, 0.8), rot=(25, 0, 0)), "head")
    eyes(b, VOID_BRIGHT, 1.55 * s, gap=0.07 * s, y=-1.12 * s, r=0.025 * s)
    # Astas ramificadas con puntas de cristal.
    for x in (-1, 1):
        base = Vector((0.1 * x * s, -1.0 * s, 1.68 * s))
        segs = [(base, Vector((0.35 * x * s, -0.95 * s, 2.1 * s))), (Vector((0.35 * x * s, -0.95 * s, 2.1 * s)), Vector((0.55 * x * s, -1.0 * s, 2.55 * s))),
                (Vector((0.25 * x * s, -0.97 * s, 1.95 * s)), Vector((0.2 * x * s, -1.2 * s, 2.3 * s))),
                (Vector((0.45 * x * s, -0.97 * s, 2.3 * s)), Vector((0.75 * x * s, -0.9 * s, 2.45 * s))),
                (Vector((0.5 * x * s, -0.98 * s, 2.45 * s)), Vector((0.45 * x * s, -1.2 * s, 2.75 * s)))]
        for a, c in segs:
            d = c - a
            mid = (a + c) / 2
            rot = d.to_track_quat("Z", "Y").to_euler()
            cyl_obj = cyl("bone__c8bca0", mid, 0.03 * s, d.length, rot=[math.degrees(r) for r in rot], verts=6)
            b.attach(cyl_obj, "head")
            b.attach(crystal(VOID_BRIGHT, c, 0.18 * s, 0.03 * s, rot=[math.degrees(r) for r in rot]), "head")
    # Corazón de cristal en el pecho.
    b.attach(crystal(VOID_BRIGHT, (0, -0.62 * s, 1.0 * s), 0.35 * s, 0.09 * s, rot=(90, 0, 0)), "hips")
    b.attach(sphere(VOID, (0, -0.6 * s, 1.0 * s), 0.14 * s), "hips")
    # Melena de musgo y cristales en el lomo.
    for i in range(7):
        y = (-0.6 + i * 0.18) * s
        b.attach(ico("moss", (0, y, 1.3 * s), 0.16 * s, scale=(1.3, 1, 0.5), noise=0.5, seed=i), "hips")
        if i % 2:
            b.attach(crystal(VOID, (0.1 * s * (1 if i % 4 == 1 else -1), y, 1.25 * s), 0.3 * s, 0.05 * s, rot=(0, 20, 0)), "hips")
    for x in (-1, 1):
        for leg in ("frontlow", "backlow"):
            b.attach(cone("chitin__0a0808", (0.22 * x * s, (-0.5 if leg == "frontlow" else 0.62) * s, 0.06), 0.06 * s, 0.03 * s, 0.12 * s), f"{leg}.{'L' if x > 0 else 'R'}")
    ao, _ = b.build()
    quad_anims(ao, 20)
    save(ao, "rey_ciervo")


ALL = {
    "aegis": aegis, "selene": selene, "hollow": hollow, "wren": wren, "ash": ash,
    **{f"fatuo_{i + 1}": (lambda i=i: wisp(i)) for i in range(3)},
    **{f"escarabajo_{i + 1}": (lambda i=i: beetle(i)) for i in range(3)},
    **{f"corteza_{i + 1}": (lambda i=i: bark(i)) for i in range(3)},
    **{f"jabali_{i + 1}": (lambda i=i: boar(i)) for i in range(3)},
    **{f"buho_{i + 1}": (lambda i=i: owl(i)) for i in range(3)},
    **{f"oso_{i + 1}": (lambda i=i: bear(i)) for i in range(3)},
    "rey_ciervo": stag_king,
}

if __name__ == "__main__":
    for name in (sys.argv[1:] or list(ALL)):
        ALL[name]()
