"""Bestiario del Bosque en HD-2D (propuesta de la tarea 19): sprites a escala del Portador (unos 27 px).

Pequeños ~0,6 (unos 16 px), medianos ~0,9 (unos 24 px), grandes ~1,3 (unos 35 px) y el jefe, claramente mayor.
Tema: el Vacío corrompe el bosque. Verdes y marrones apagados con cristales violetas y ojos que brillan.
Salida: src/Game/art/enemies/<id>.png y la lámina tools/art/salida/enemigos_lamina.png (con Aegis para comparar).
"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, "..", ".."))
sys.path.insert(0, HERE)
from PIL import Image, ImageDraw, ImageFont
from spr import native, full

O = "#07060c"
VOID = ("#5a2a9a", "#8a4ad8", "#c8a0ff")       # cristal del Vacío
EYE = "#e8c0ff"                                 # ojos corrompidos

ENEMIES = {
    # Pequeño. Fuego fatuo corrupto: flota, estalla al morir.
    "fatuo": ("""
......v......
.....vvv.....
....vvcvv....
...vvcccvv...
..vvccwccvv..
..vccwwwccv..
..vccwkwccv..
..vvcwwwcvv..
...vvcccvv...
....vvcvv....
.....vvv.....
....v.v.v....
...v..v..v...
.....v.v.....""", dict(O=O, v=VOID, c=("#3a8ad8", "#6ae0ff", "#c8f8ff"), w="#ffffff", k="#5a2a9a")),
    # Pequeño. Escarabajo de obsidiana: caparazón con cresta de cristal; hay que voltearlo.
    "escarabajo": ("""
.......v.v.......
......vvvvv......
...ssssvvvssss...
..sssssscsssssss.
.ssssssscsssssss.
.ssssssscssssss.
.ssssssscssssss..
..ssssssssssss...
.h.hhhhhhhhh.h...
h..heehhheeh..h..
...h..mm.m..h....
..h...........h..""", dict(O=O, s=("#120c1c", "#22183a", "#3a2c5a"), v=VOID, c="#8a4ad8",
                          h=("#1a1414", "#2a2020", "#3a2c2c"), e=EYE, m="#c8bca0")),
    # Mediano. Corteza hueca: leñador del bosque convertido en corteza; escudo de madera al frente.
    "corteza": ("""
.......vv.v........
......vvvvvv.......
.....bbbbbbbb......
....bbbbbbbbbb.....
....bbkeebkeeb.....
....bbbbbbbbbb.....
.....bbmmmmbb......
..llllbbbbbbllll...
.lllllbbbbbblllll..
.llwwwwwwwwbbbllll.
.l.wwwwwwwwwbbb.ll.
.l.wwwvwwwwwbbb.l..
.l.wwwwwvwwwbbb.l..
...wwwwwwwwwbbb....
...wwwwwwwwwbbb....
....wwwwwwwbbbb....
.....bbb...bbb.....
.....bbb...bbb.....
....bbbb...bbbb....
...rrrr.....rrrr...""", dict(O=O, b=("#2a1e14", "#4a3420", "#6a4a2c"), k="#120c08", e=EYE, m="#1a120c",
                              l=("#1e3a1a", "#2c5426", "#3e7034"), w=("#3a2a18", "#5a4024", "#7a5a34"), v=VOID,
                              r=("#2a1e14", "#3a2a1c", "#4a3424"))),
    # Mediano. Jabalí espinoso: embiste en línea recta; esquiva y castígalo por la espalda.
    "jabali": ("""
...................vv....
.........v.v.v....vvv....
.......vvvvvvvvv.vv......
.....ppppppppppppp.......
...pppppppppppppppp......
..pppppppppppppppppp.....
.ppppppppppppppppppppp...
.pppppppppppppppppppekp..
pppppppppppppppppppppnnt.
.ppppppppppppppppppppnn.t
..ppppppppppppppppppp....
...hh..hh......hh..hh....
...hh..hh......hh..hh....
..hhh.hhh.....hhh.hhh....""", dict(O=O, p=("#2a1c14", "#4a3020", "#6a4630"), v=VOID, e=EYE, k="#2a0a3a",
                                  n=("#3a2420", "#5a3a30", "#7a5040"), t="#e8dcc0", h=("#1a1210", "#2a1e18", "#3a2a20"))),
    # Mediano. Búho rúnico: sus alas de runas reflejan la magia; se le vence con golpes físicos o rodeándolo.
    "buho": ("""
.......oo.....oo.......
.......ooo...ooo.......
.......ooooooooo.......
......ooeeoooeeoo......
......oeyeoooeyeo......
......ooeeo.oeeoo......
.......ooooaoooo.......
.uu...ooooooooooo...uu.
.uuu.oooofooofoooo.uuu.
uuuuuooooooooooooouuuuu
uurruuoooofooofooouurru
uuruuuuoooooooooouuuruu
uurrruuuoooooooouuurrru
.uuruu.uoooooooou.uuru.
..uuu...ooooooo...uuu..
...u.....o...o.....u...
.........yy..yy........""", dict(O=O, o=("#2a2418", "#4a3e2a", "#6a5a3c"), e=("#2a1a3a", "#3a2a5a", "#5a4a7a"),
                                   y="#ffd34d", a="#c8a040", f="#8a7a5a", u=("#1e1a2e", "#2e2a48", "#4a4268"),
                                   r="#3ce0ff")),
    # Grande. Oso de musgo: se regenera sobre el musgo; quema el musgo o sácalo de él.
    "oso": ("""
..........vv.....vv.......
.........vvvv...vvvv......
......mmmmvvmmmmmvvmm.....
.....mmmmmmmmmmmmmmmmm....
....mmmmmmmmmmmmmmmmmmm...
...mmmmmmmmmmmmmmmmmmmmm..
...mmmmbbbbbbbbbbbmmmmmm..
..mmmmbbbbbbbbbbbbbbmmmmm.
..mmmbbbbbbbbbbbbbbbbmmmm.
..mmbbbbbbbbbbbbbbbbbbmmm.
..mbbbbbbbbbbbbbbbbbbbbmm.
..bbbbbbbbbbbbbbbbbbbbbbm.
.bbbbbbbbbbbbbbbbbbbbbbbb.
.bbbbbbbbbbbbbbbbbbbbbbbbb
.bbbbbbbbbbbbbbbbbbbbbbbbb
bbbbbbbbbbbbbbbbbbbbbbbbbb
bbbbbbbbbbbbbbbbbbebbbbebb
bbbbbbbbbbbbbbbbbbbbbbbbbb
bbbbbbbbbbbbbbbbbbbbnnnbbb
.bbbbbbbbbbbbbbbbbbbnnnbb.
.bbbbbbbbbbbbbbbbbbbbtbtb.
..bbbbbbbbbbbbbbbbbbbbbb..
..bbbbbbbbbbbbbbbbbbbbbb..
..bbbbb.bbbbbbbbb.bbbbbb..
..bbbb...bbbbbbb...bbbbb..
.bbbbb...bbbbbbb...bbbbbb.
.ccc.c...........c.ccc....""", dict(O=O, m=("#1e3a1a", "#2c5426", "#3e7034"), v=VOID,
                                      b=("#2a1e16", "#3e2c20", "#58402c"), e=EYE, n="#120c0a", t="#e8dcc0",
                                      c="#c8bca0")),
}

# Jefe (unos 50 px, casi el doble que un Portador). Se dibuja la mitad izquierda y se refleja.
BOSS_HALF = """
..c..........c..........
..v..........v..........
..t...c......t..........
..t...v.....tt..........
..tt..t.....t.....c.....
...t..t....tt.....v.....
...tt.tt...t......t.....
....t..t..tt.....tt.....
c...tt.tt.t.....tt......
v....tt.ttt....tt.......
tt....ttttt...tt........
.ttt...tttt..tt.........
...ttt..tttttt..........
.....tttttttt...........
........tttttt..........
..........tttt..........
............ttt.........
.......aaa...ttff.......
.......aaaa...tfffffffff
........aaaa.fffffffffff
.........aaaffffffffffff
...........fffffffffffff
...........ffkkeffffffff
...........ffkeeffffffff
............fffffffffffg
............ffffffffffgg
.............fffffffgggg
..............fffffgggnn
..............mmffgggggn
.........v...mmmmmgggggg
........vvmmmmmmmmmmmmmm
.......vvmmmmmmmmmmmmmmm
......vmmmmmmmmmmmmmmvvv
.....mmmmmmmmbbbbbbbvvcc
.....mmmmmbbbbbbbbbbvcww
.....mmmmbbbbbbbbbbbvcww
....vmmmbbbbbbbbbbbbvvcc
....vmmbbbbbbbbbbbbbbvvv
.....mbbbbbbbbbbbbbbbbbb
.....bbbbbbbbbbbbbbbbbbb
......bbbbbbbbbbbbbbbbbb
......bbbbbbbbbbbbbbbbbb
.......bbbbbbbbbbbbbbbbb
.......bbbb..bbbbbbbbbbb
.......bbb....bbbb......
.......bbb....bbb.......
.......lll....lll.......
.......lll....lll.......
.......ll.....ll........
......hhh....hhh........
"""
BOSS_PAL = dict(O=O,t=("#3a2c20","#5a4430","#7a6040"),c="#e0c8ff",v=VOID,a=("#2a2018","#40301f","#5a4430"),
 f=("#2e2620","#463a2e","#64523e"),k="#07060c",e="#c8a0ff",g=("#8a8478","#b0a898","#d8d0c0"),n="#1a1410",
 m=("#1e3a1a","#2c5426","#3e7034"),b=("#221c18","#352a22","#4a3a2c"),w="#ffffff",l=("#2a2018","#3a2c20","#4a3a2a"),
 h=("#0e0c0e","#1a1618","#2a2428"))
BOSS = ("rey_ciervo", BOSS_HALF, BOSS_PAL)

INFO = {
    "fatuo": ("Fatuo", "Pequeño · explota al morir"),
    "escarabajo": ("Escarabajo de obsidiana", "Pequeño · hay que voltearlo"),
    "corteza": ("Corteza hueca", "Mediano · escudo de frente"),
    "jabali": ("Jabalí espinoso", "Mediano · embiste"),
    "buho": ("Búho rúnico", "Mediano · refleja la magia"),
    "oso": ("Oso de musgo", "Grande · se regenera en el musgo"),
    "rey_ciervo": ("El Rey Ciervo", "Jefe · 3 fases y runas"),
}

# Formas por nivel (1-19, 20-39, 40-60): mismos nombres que en PrototypeContent.
FORMS = {
    "fatuo": ["Fatuo", "Fatuo voraz", "Fatuo del abismo"],
    "escarabajo": ["Escarabajo de obsidiana", "Escarabajo de cristal", "Escarabajo coronado"],
    "corteza": ["Corteza hueca", "Corteza nudosa", "Corteza ancestral"],
    "jabali": ["Jabalí espinoso", "Jabalí de cuarzo", "Jabalí colmillo de vacío"],
    "buho": ["Búho rúnico", "Búho vigía", "Gran búho rúnico"],
    "oso": ["Oso de musgo", "Oso cristalino", "Oso del abismo"],
}


import numpy as np

WITH_LEGS = {"escarabajo", "corteza", "jabali", "oso", "rey_ciervo"}


def _hash(x, y, seed):
    return ((x * 73856093) ^ (y * 19349663) ^ (seed * 83492791)) & 0xFFFF


def _mix(hex_a, hex_b, t):
    a = [int(hex_a[i:i + 2], 16) for i in (1, 3, 5)]
    b = [int(hex_b[i:i + 2], 16) for i in (1, 3, 5)]
    return "#" + "".join(f"{round(x + (y - x) * t):02x}" for x, y in zip(a, b))


def evolve(grid, pal, stage):
    """Forma 2 y 3: el Vacío avanza. Brotan cristales del contorno superior y los colores se oscurecen hacia
    el violeta. stage 0 es la forma base."""
    w = max(len(r) for r in grid)
    grid = [r.ljust(w, ".") for r in grid]
    if stage == 0:
        return grid, pal
    pad = 2 * stage
    rows = [list("." * w) for _ in range(pad)] + [list(r) for r in grid]
    tops = {}
    for x in range(w):
        for y, r in enumerate(rows):
            if r[x] != ".":
                tops[x] = y
                break
    every = 4 if stage == 1 else 3
    for x, y in tops.items():
        if _hash(x, y, stage) % every:
            continue
        height = 1 + _hash(x, y, 7) % (stage + 1)
        for k in range(1, height + 1):
            if y - k >= 0:
                rows[y - k][x] = "v" if k < height else "q"
    tint = 0.22 if stage == 1 else 0.45
    target = "#2a1446"
    new = {}
    for k, v in pal.items():
        if k in ("O", "v", "q"):
            new[k] = v
        elif isinstance(v, tuple):
            new[k] = tuple(_mix(c, target, tint) for c in v)
        else:
            new[k] = v if k in ("e", "w", "c", "k") else _mix(v, target, tint)
    new["v"] = VOID
    new["q"] = "#e0c8ff"
    return ["".join(r) for r in rows], new


def _shift_rows(grid, start, dx):
    return [(("." * dx + r[:-dx]) if dx > 0 else (r[-dx:] + "." * (-dx))) if i >= start else r for i, r in enumerate(grid)]


def _bob(grid):
    return grid[1:] + ["." * len(grid[0])]


def _squash(grid):
    k = max(1, len(grid) // 3)
    return ["." * len(grid[0])] + grid[:k] + grid[k + 1:]


def frames(grid, legs):
    """Reposo ×2 y caminar ×4, como espera SpriteSheets.Enemy."""
    w = max(len(r) for r in grid)
    grid = [r.ljust(w, ".") for r in grid]
    idle = [grid, _squash(grid)]
    if legs:
        start = len(grid) - 4
        walk = [_shift_rows(grid, start, 1), _bob(grid), _shift_rows(grid, start, -1), _bob(grid)]
    else:
        walk = [grid, _bob(grid), grid, _squash(grid)]
    return idle + walk


def save_sheet(frame_grids, pal, path):
    nats = [native(f, pal)[0] for f in frame_grids]
    h = max(n.shape[0] for n in nats); w = max(n.shape[1] for n in nats)
    sheet = np.zeros((h, w * len(nats), 4), np.uint8)
    for i, n in enumerate(nats):
        sheet[h - n.shape[0]:, i * w:i * w + n.shape[1]] = n
    Image.fromarray(sheet, "RGBA").save(path)
    return nats[0]


def main():
    out = os.path.join(REPO, "src/Game/art/enemies")
    sheet_dir = os.path.join(HERE, "salida")
    os.makedirs(out, exist_ok=True); os.makedirs(sheet_dir, exist_ok=True)
    sprites = {}
    for eid, (art, pal) in ENEMIES.items():
        grid = art.strip("\n").split("\n")
        for stage in range(3):
            g, p = evolve(grid, pal, stage)
            first = save_sheet(frames(g, eid in WITH_LEGS), p, os.path.join(out, f"{eid}_{stage + 1}_sheet.png"))
            sprites[f"{eid}_{stage + 1}"] = first
        print(eid, sprites[f"{eid}_1"].shape[:2], sprites[f"{eid}_3"].shape[:2])
    boss_grid = full(BOSS[1].strip("\n").split("\n"), True)
    sprites["rey_ciervo"] = save_sheet(frames(boss_grid, True), BOSS[2], os.path.join(out, "rey_ciervo_sheet.png"))
    print("rey_ciervo", sprites["rey_ciervo"].shape[:2])
    # Lámina a escala real entre ellos (×6), con Aegis como referencia de tamaño.
    aegis = Image.open(os.path.join(REPO, "src/Game/art/heroes/aegis.png"))
    order = ["aegis"] + [f"{e}_{n}" for e in ENEMIES for n in (1, 2, 3)] + ["rey_ciervo"]
    scale = 4
    imgs = {"aegis": aegis, **{k: Image.fromarray(v, "RGBA") for k, v in sprites.items()}}
    widths = [max(imgs[k].width * scale + 30, 270) for k in order]
    H = max(imgs[k].height for k in order) * scale + 130
    sheet = Image.new("RGB", (sum(widths) + 40, H), (10, 12, 18))
    d = ImageDraw.Draw(sheet)
    fb = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSerif-Bold.ttf", 20)
    fs = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", 15)
    x = 40
    base = H - 90
    for k, w in zip(order, widths):
        im = imgs[k].resize((imgs[k].width * scale, imgs[k].height * scale), Image.NEAREST)
        cx = x + (w - im.width) // 2
        sheet.paste(im, (cx, base - im.height), im)
        if k == "aegis":
            name, desc = "Aegis", "Portador · referencia"
        elif k == "rey_ciervo":
            name, desc = INFO[k]
        else:
            fam, n = k.rsplit("_", 1)
            name, desc = FORMS[fam][int(n) - 1], ("Nv 1-19", "Nv 20-39", "Nv 40-60")[int(n) - 1]
        d.text((x + w // 2, base + 22), name, font=fb, fill=(243, 234, 214) if k != "aegis" else (106, 224, 255), anchor="mm")
        d.text((x + w // 2, base + 48), desc, font=fs, fill=(255, 194, 60), anchor="mm")
        d.text((x + w // 2, base + 68), f"{imgs[k].height} px", font=fs, fill=(140, 150, 180), anchor="mm")
        x += w
    sheet.save(os.path.join(sheet_dir, "enemigos_lamina.png"))


if __name__ == "__main__":
    main()
