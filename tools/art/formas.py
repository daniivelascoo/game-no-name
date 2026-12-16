"""Formas 2 y 3 de cada criatura del Bosque, dibujadas a mano (tarea 19).

Cada forma cambia la silueta, no solo el color: el Vacío avanza y la criatura crece y se vuelve más temible.
Las criaturas simétricas se dibujan por la mitad izquierda (la última columna es el centro) y se reflejan.
"""
O = "#07060c"
VOID = ("#5a2a9a", "#8a4ad8", "#c8a0ff")
EYE = "#e8c0ff"
SHARD = "#e0c8ff"

# (dibujo, paleta, reflejar)
FORMS_ART = {
    "fatuo": [
        # Fatuo voraz: llama más alta con lenguas y una boca llena de dientes.
        ("""
.......v.......
......vvv...v..
..v..vvcvv.vv..
..vvvvcccvvvv..
...vvccwccvv...
..vvccwwwccvv..
.vvccwwwwwccvv.
.vccwkwwwkwccv.
.vccwwwwwwwccv.
.vccktktktkccv.
.vvcckkkkkccvv.
..vvcctktccvv..
...vvcccccvv...
....vvvcvvv....
...v..vvv..v...
..v..v.v.v..v..
.....v...v.....""", dict(O=O, v=VOID, c=("#5a3ad8", "#8a7aff", "#d8c8ff"), w="#ffffff", k="#1a0a2a",
                         t="#f0e8ff"), False),
        # Fatuo del abismo: un núcleo negro con un solo ojo y esquirlas que lo orbitan.
        ("""
.........q
.........v
..q.....vv
..v....vvd
......vvdd
.....vvddd
....vvdddd
.q.vvdddee
.v.vdddeyy
...vdddeyk
...vdddeyy
...vvdddee
....vvdddd
.....vvddd
......vvdd
.......vvv
....q...vv
....v...v.
.......v..""", dict(O=O, v=VOID, d=("#0e0818", "#1a1030", "#2a1a48"), e="#8a4ad8", y="#ffd0ff",
                    k="#000000", q=SHARD), True),
    ],
    "escarabajo": [
        # Escarabajo de cristal: el caparazón ya es cristal azul con destellos y una cresta más alta.
        ("""
........vq
.......vvc
....gggvvc
..gggggggc
.ggggxgggc
.gggxxgggc
.ggggggggc
..gggggggg
...ggggggg
.h.hhhhhhh
h..heehhhh
...h..m.mm
..h.......""", dict(O=O, g=("#2a3a7a", "#4a6ac8", "#9ac8ff"), x="#e0f0ff", c="#8a4ad8", v=VOID, q=SHARD,
                    h=("#1a1414", "#2a2020", "#3a2c2c"), e=EYE, m="#c8bca0"), True),
        # Escarabajo coronado: corona de esquirlas, caparazón negro con vetas y mandíbulas grandes.
        ("""
...q...q..q
...v...v..v
...vv.vv.vv
....vvvvvvv
.....sssvvc
..sssssssvc
.sssssxsssc
ssssssxsssc
sssssssssss
sssssssssss
.sssssssssh
..hhhhhhhhh
.hhhheeehhh
h..hhhhhhhh
..mm....hhh
.m..m......
h..........""", dict(O=O, s=("#0e0a16", "#1e1630", "#3a2c5a"), x="#c8a0ff", c="#c8a0ff", v=VOID, q=SHARD,
                    h=("#1a1414", "#2a2020", "#3a2c2c"), e=EYE, m="#e8dcc0"), True),
    ],
    "corteza": [
        # Corteza nudosa: le brotan ramas de la cabeza y el escudo tiene espinas.
        ("""
....t.....t..t.......
....tt.vv.t.tt.......
.....tvvvvtt.........
......bbbbbbbb.......
.....bbobbbbbbb......
.....bbkeebkeebb.....
.....bbbbbbbbbbb.....
......bmmmmmmbb......
...llllbbbbbbbllll...
..lllllbbbbbbblllll..
..lllwwwwwwwwwbbblll.
..l.wwswwwwwswbbb.ll.
..l.wwwwwvwwwwbbb.l..
..l.wwwwvvvwwwbbb.l..
....wwwwwvwwwwbbb....
....wwswwwwwswbbb....
....wwwwwwwwwwbbb....
.....wwwwwwwwwbbbb...
......bbb...bbbb.....
......bbb....bbb.....
.....bbbb....bbbb....
....rrrrr...rrrrr....""", dict(O=O, b=("#2a1e14", "#4a3420", "#6a4a2c"), k="#120c08", e=EYE, m="#1a120c",
                              o="#120c08", t=("#2a1e14", "#3a2a1c", "#5a4028"), s="#e8dcc0",
                              l=("#1e3a1a", "#2c5426", "#3e7034"), w=("#3a2a18", "#5a4024", "#7a5a34"), v=VOID,
                              r=("#2a1e14", "#3a2a1c", "#4a3424")), False),
        # Corteza ancestral: copa de árbol con cristales, ojos de farol y raíces por pies.
        ("""
..t..q....t....q..t....
..tt.v...ttt...v.tt....
...tttt.tt.tt.tttt.....
....ttttt...ttttt......
......tbbbbbbbbt.......
.....bbbbbbbbbbbb......
.....bbyybbbbyybb......
.....bbyybbbbyybb......
.....bbbbbbbbbbbb......
......bnnnnnnnnb.......
...lllbbbbbbbbbblll....
..llllbbbbbbbbbbllll...
..lllwwwwwwwwwwbbbllll.
..l.wwvwwwwwwvwbbbb.ll.
..l.wwwwwvvwwwwbbbb.l..
..l.wwwwvqqvwwwbbbb.l..
..l.wwwwwvvwwwwbbbb.l..
....wwvwwwwwwvwbbbb....
....wwwwwwwwwwwbbbb....
.....wwwwwwwwwwbbbbb...
......bbbb...bbbbb.....
......bbbb....bbbb.....
.....bbbbb....bbbbb....
...rrrrrr.r..rrrrrrr...
..r..r...r....r...r....""", dict(O=O, b=("#1e1610", "#3a2a1c", "#5a4028"), y=EYE, n="#0a0806",
                                 t=("#1e1610", "#2e2218", "#4a3624"), q=SHARD, v=VOID,
                                 l=("#1a2a2a", "#26403a", "#36584c"), w=("#2a2018", "#463424", "#644a30"),
                                 r=("#1e1610", "#2e2218", "#3e2e20")), False),
    ],
    "jabali": [
        # Jabalí de cuarzo: lomo de cristales en hilera y colmillos más largos.
        ("""
......q....q....q..........
.....vq...vq...vq...q......
....vvv..vvv..vvv..vq......
...vvvvvvvvvvvvvvvvvv......
...ppppppppppppppppppp.....
..pppppppppppppppppppppp...
.ppppppppppppppppppppppp...
.ppppppppppppppppppppppekp.
pppppppppppppppppppppppnnnt
.ppppppppppppppppppppppnn.t
..pppppppppppppppppppp...t.
...hh..hh.......hh..hh.....
...hh..hh.......hh..hh.....
..hhh.hhh......hhh.hhh.....""", dict(O=O, p=("#2a2430", "#44384a", "#5e4e66"), v=VOID, q=SHARD, e=EYE,
                                    k="#2a0a3a", n=("#3a2a34", "#5a404c", "#7a5866"), t="#f0e8ff",
                                    h=("#1a1214", "#2a1e22", "#3a2a30")), False),
        # Jabalí colmillo de vacío: más grande, grietas que brillan y colmillos de cristal enormes.
        ("""
.......q.....q.....q..........
......vq....vq....vq..........
.....vvv...vvv...vvv..q.......
....vvvvv.vvvvv.vvvvvvq.......
...vvvvvvvvvvvvvvvvvvvv.......
...dddddddddddddddddddddd.....
..ddddddcdddddddcddddddddd....
.dddddddcddddddddcddddddddd...
.ddddddcddddddddddcdddddekd...
dddddddcdddddddddddddddddnnn..
ddddddddddddddddddddddddnnnn.q
.dddddddddddddddddddddddnn..vq
..dddddddddddddddddddddd...vv.
...ddddddddddddddddddddd..vv..
...hhh..hhh.......hhh..hhh....
...hhh..hhh.......hhh..hhh....
..hhhh.hhhh......hhhh.hhhh....""", dict(O=O, d=("#160e1c", "#2a1a30", "#3e2848"), c="#c8a0ff", v=VOID,
                                       q=SHARD, e=EYE, k="#000000", n=("#2a1a30", "#3e2848", "#5a3a66"),
                                       h=("#0e0a10", "#1a1420", "#2a2030")), False),
    ],
    "buho": [
        # Búho vigía: penachos más altos, tercer ojo rúnico en la frente y runa en el pecho.
        ("""
......o.........o......
......oo.......oo......
.......oo.....oo.......
.......ooooroooo.......
......ooeeoooeeoo......
......oeyeoooeyeo......
......ooeeo.oeeoo......
.......ooooaoooo.......
.uu...ooooooooooo...uu.
.uuu.ooooorrroooo..uuu.
uuuuuoooorooorooouuuuuu
uurruuooooorrroooouurru
uuruuuuoooooooooouuuruu
uurrruuuoooooooouuurrru
.uuruu.uoooooooou.uuru.
..uuu...ooooooo...uuu..
...u.....o...o.....u...
.........yy..yy........""", dict(O=O, o=("#22202e", "#3a3650", "#585276"), e=("#2a1a3a", "#3a2a5a", "#5a4a7a"),
                                    y="#ffd34d", a="#c8a040", u=("#161428", "#26223e", "#40385e"), r="#3ce0ff"), False),
        # Gran búho rúnico: más grande, con corona de runas y alas cubiertas de runas.
        ("""
.........r.....
.........rr....
..........oo...
..........ooo.r
.........ooooor
........ooeeeoo
........oeyyyeo
........oeyyyeo
........ooeeeoo
.........oooooa
.uu.....ooooooo
.uuu...oooooooo
uuuuu.ooooofooo
uurruuoooooffoo
uuruuuooooooooo
urrruuuoooofooo
urururuoooooooo
.uurruuuooooooo
..uuuu.uooooooo
...uuu..ooooooo
....u.....oo...
.........yy....""", dict(O=O, o=("#1a1826", "#2e2a44", "#4a4466"), e=("#2a1a3a", "#4a2a6a", "#7a5aaa"),
                        y="#3ce0ff", a="#c8a040", f="#3ce0ff", u=("#120e22", "#221c3a", "#3a305a"),
                        r="#3ce0ff"), True),
    ],
    "oso": [
        # Oso cristalino: el musgo del lomo se ha vuelto placas de cristal y las garras también.
        ("""
...........q......q.........
..........vq.....vq.........
.....q...vvv....vvv..q......
.....vq.vvvvv..vvvvvvq......
......gggggggggggggggg......
.....gggggggggggggggggg.....
....ggggggggggggggggggggg...
...gggggbbbbbbbbbbbggggggg..
..ggggbbbbbbbbbbbbbbbgggggg.
..gggbbbbbbbbbbbbbbbbbbgggg.
..ggbbbbbbbbbbbbbbbbbbbbggg.
..gbbbbbbbbbbbbbbbbbbbbbbgg.
..bbbbbbbbbbbbbbbbbbbbbbbbg.
.bbbbbbbbbbbbbbbbbbbbbbbbbb.
.bbbbbbbbbbbbbbbbbbbbbbbbbbb
.bbbbbbbbbbbbbbbbbbbbbbbbbbb
bbbbbbbbbbbbbbbbbbbbbbbbbbbb
bbbbbbbbbbbbbbbbbbbebbbbebbb
bbbbbbbbbbbbbbbbbbbbbbbbbbbb
bbbbbbbbbbbbbbbbbbbbbnnnbbbb
.bbbbbbbbbbbbbbbbbbbbnnnbbb.
.bbbbbbbbbbbbbbbbbbbbbtbtbb.
..bbbbbbbbbbbbbbbbbbbbbbbb..
..bbbbbbbbbbbbbbbbbbbbbbbb..
..bbbbbb.bbbbbbbbbb.bbbbbb..
..bbbbb...bbbbbbbb...bbbbb..
.bbbbbb...bbbbbbbb...bbbbbb.
.ggg.g............g.ggg.....""", dict(O=O, g=("#3a2a7a", "#6a4ac8", "#b8a0ff"), v=VOID, q=SHARD,
                                     b=("#24202a", "#38303e", "#504454"), e=EYE, n="#120c10", t="#e8dcc0"), False),
        # Oso del abismo: enorme, negro, con cuernos de cristal y el pecho agrietado de luz.
        ("""
............q.......q...........
...........vq......vq...........
.....q....vvv.....vvv...q.......
....vq...vvvvv...vvvvv.vq.......
...vvv..vvvvvvv.vvvvvvvvv.......
...vvvvvdddddddddddddddvvv......
...vvvdddddddddddddddddddvv.....
..vvdddddddddddddddddddddddv....
..vddddddddcddddddddcdddddddv...
..dddddddddcdddddddddcddddddd...
..ddddddddcdddddddddddcdddddd...
..dddddddddddddddddddddddddddd..
.ddddddddddddddddddddddddddddd..
.dddddddddddddddddddddddddddddd.
.dddddddddddddddddddddddddddddd.
ddddddddddddddddddddddddddddddd.
dddddddddddddddddddddeeddddeeddd
dddddddddddddddddddddeeddddeeddd
dddddddddddddcdddddddddddddddddd
ddddddddddddcccddddddddddnnnnddd
.dddddddddddcqcddddddddddnnnndd.
.ddddddddddddcddddddddddddtdtdd.
..dddddddddddddddddddddddddddd..
..dddddddddddddddddddddddddddd..
..ddddddd.dddddddddddd.ddddddd..
..dddddd...dddddddddd...dddddd..
.ddddddd...dddddddddd...ddddddd.
.qqq.q..............q.qqq.......""", dict(O=O, d=("#100a14", "#1e1424", "#302238"), c="#c8a0ff", v=VOID,
                                         q=SHARD, e="#ff8ae0", n="#000000", t="#f0e8ff"), False),
    ],
}
