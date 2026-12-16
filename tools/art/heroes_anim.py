"""Hojas de animación de los cinco Portadores (tarea 01): 3 filas (abajo, arriba, lado) × 5 columnas
(quieto, respirar, paso A, quieto, paso B), como espera SpriteSheets.Hero.

La vista de frente sale de heroes.py. La de espalda es la de frente reflejada (el escudo, el báculo o el arco
quedan al otro lado) sin la cara; la de lado está dibujada aquí, mirando a la derecha (el juego la refleja para
la izquierda). Salida: src/Game/art/heroes/<id>_sheet.png y tools/art/salida/heroes_animacion.png.
"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, "..", ".."))
sys.path.insert(0, HERE)
import numpy as np
from PIL import Image
from spr import native
from heroes import HEROES

# Píxeles de la cara (fila inicial, fila final, {letra de la cara: letra del pelo o del yelmo}) para la espalda.
BACK = {
    "aegis": (4, 5, {"k": "a", "c": "a"}),
    "selene": (5, 7, {"f": "h"}),
    "hollow": (5, 7, {"k": "u", "q": "u"}),
    "wren": (2, 4, {"f": "h", "k": "h"}),
    "ash": (2, 4, {"f": "h", "k": "h"}),
}

SIDE = {
    "aegis": ("""
.....c.........
.....aa......B.
......aaaaa..b.
.....aaaaaaa.b.
.....aaaakkk.b.
.....aaaaccc.b.
......aaaaa..b.
....aaaaaaa..b.
..ssaaaaaaaa.b.
.svvaaacaaaahhh
.svvaaacaaaaahh
.svwaaaaaaaaa..
.svvaaacaaa....
.svvaaacaaa....
..ssddddddd....
....aaaaaaa....
....aaa..aa....
....aac..ca....
....aaa..aa....
....aaa..aa....
....aac..ca....
...aaaa..aaa...
...aaaa..aaa...""", {}),
    "selene": ("""
...........cc..
..........cxxc.
..........cxxc.
....hhhh...cc..
...hhhhhh..pp..
...hhhhffh.pp..
...hhhfffk.pp..
....hhfff..pp..
.....iiii..pp..
....iiiiiifpp..
....iiiciiifp..
....iiiciii.pp.
.....ggggg..pp.
.....iiiii..pp.
.....iiciii.pp.
....iiiiiii.pp.
....iiiciiii.pp
...iiiiiiiii.pp
...iiii.iiii...
....dd...dd....
....dd...dd....
...ddd...ddd...""", {"k": "#1a1220"}),
    "hollow": ("""
...........xx..
..........xxxx.
....uuuu..xqqx.
...uuuuuu.xqqx.
..uuuuuuuu.xx..
..uuuukkkk.pp..
..uuukkkqk.pp..
..uuuukkkk.pp..
..uuuuuuuu.pp..
...uummmmuupp..
..uummmmmmmfp..
..uummmqmmm.p..
..uummmmmmm.pp.
...ummmqmm..pp.
....mmmmmm..pp.
....mmmmmmm.pp.
....mmmmqmm.pp.
...mmmmmmmmm.pp
...mmmmmmmmm.pp
..mmmmm.mmmmm..
..mmmm...mmmm..
....dd....dd...
...ddd...ddd...""", {}),
    "wren": ("""
....hhhh....y..
...hhhhhh...yy.
..hhhhfff...y.y
..hhhfkff...y.y
...hhfff....y.y
...wwwccw...y.y
..wwwwcwwwffy.y
..wwwwcwww..y.y
..ww.llllll.y.y
..w..lllcll..yy
.....llllll...y
.....ggggg.....
.....llllll....
.....lll.lll...
.....ttt..tt...
.....ttt..tt...
.....ttt..tt...
.....tt...tt...
....ttt...ttt..
....ddd...ddd..""", {}),
    "ash": ("""
....hhhhh......
...hhhhhhh.....
...hhhhfff.....
...hhhfkff.....
....hfffff.....
....rrrrrr.....
...ttrrrtttt...
..ttttteettt...
..ttt.teeettff.
..tt..tttett.ll.
..tt..ttttt.lool
..ff..tttet.loyol
......ttttt.lool
......ttettt.ll.
......tttttt....
......tttett....
.....ttttttt....
.....tte..ett...
.....ttt...tt...
......dd...dd...
.....ddd...ddd..""", {}),
}


def grid_of(art):
    rows = art.strip("\n").split("\n")
    w = max(len(r) for r in rows)
    return [r.ljust(w, ".") for r in rows]


# Lo que de espalda se ve por detrás en todo el cuerpo (el escudo de Aegis muestra su reverso).
BACK_ALL = {"aegis": {"v": "s", "w": "s"}}


def back_of(front, hid):
    start, end, swap = BACK[hid]
    whole = BACK_ALL.get(hid, {})
    rows = [r[::-1] for r in front]
    return ["".join(swap.get(c, c) if start <= y <= end else whole.get(c, c) for c in r) for y, r in enumerate(rows)]


def legs_start(grid):
    return len(grid) - 6


def lift(grid, left):
    """Paso de frente o de espalda: una pierna sube un píxel."""
    start = legs_start(grid)
    w = len(grid[0])
    half = w // 2
    out = [list(r) for r in grid]
    for y in range(start, len(grid)):
        for x in range(w):
            if (x < half) != left:
                continue
            below = grid[y + 1][x] if y + 1 < len(grid) else "."
            out[y][x] = below
    return ["".join(r) for r in out]


def stride(grid, dx):
    """Paso de lado: las piernas se adelantan o se atrasan un píxel."""
    start = legs_start(grid)
    return [(("." * dx + r[:-dx]) if dx > 0 else (r[-dx:] + "." * -dx)) if i >= start else r
            for i, r in enumerate(grid)]


def breathe(grid):
    """El torso baja un píxel; las piernas no se mueven."""
    start = legs_start(grid)
    top = grid[:start]
    return ["." * len(grid[0])] + top[:-1] + grid[start:]


def row_frames(grid, side):
    if side:
        return [grid, breathe(grid), stride(grid, 1), grid, stride(grid, -1)]
    return [grid, breathe(grid), lift(grid, True), grid, lift(grid, False)]


def main():
    out_dir = os.path.join(REPO, "src/Game/art/heroes")
    preview = []
    for hid, (art, pal) in HEROES.items():
        front = grid_of(art)
        side_art, extra = SIDE[hid]
        side = grid_of(side_art)
        palette = {**pal, **extra}
        rows = [row_frames(front, False), row_frames(back_of(front, hid), False), row_frames(side, True)]
        nats = [[native(f, palette)[0] for f in r] for r in rows]
        fh = max(n.shape[0] for r in nats for n in r)
        fw = max(n.shape[1] for r in nats for n in r)
        sheet = np.zeros((fh * 3, fw * 5, 4), np.uint8)
        for ry, r in enumerate(nats):
            for cx, n in enumerate(r):
                ox = cx * fw + (fw - n.shape[1]) // 2
                sheet[ry * fh + fh - n.shape[0]:ry * fh + fh, ox:ox + n.shape[1]] = n
        Image.fromarray(sheet, "RGBA").save(os.path.join(out_dir, f"{hid}_sheet.png"))
        preview.append(sheet)
        print(hid, fw, fh)
    # Lámina de comprobación: las cinco hojas una debajo de otra, ×4.
    w = max(p.shape[1] for p in preview); h = sum(p.shape[0] for p in preview)
    big = np.zeros((h, w, 4), np.uint8)
    y = 0
    for p in preview:
        big[y:y + p.shape[0], :p.shape[1]] = p
        y += p.shape[0]
    img = Image.fromarray(big, "RGBA")
    bg = Image.new("RGBA", img.size, (16, 20, 32, 255)); bg.alpha_composite(img)
    bg.resize((img.width * 4, img.height * 4), Image.NEAREST).save(os.path.join(HERE, "salida", "heroes_animacion.png"))


if __name__ == "__main__":
    main()
