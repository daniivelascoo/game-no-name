---
name: nueva-sala
description: Crear o editar salas de La Última Llama en formato .room (forma libre, puertas, enemigos, decoración e interactuables) y comprobar que el generador las acepta. Úsala para diseñar salas de cualquier mundo, arenas de jefe o el Santuario.
---

# Nueva sala

Archivo: `src/Game/content/worlds/<mundo>/rooms/<id>.room`. El Santuario está en `content/worlds/<mundo>/santuario.room`.

```
id: cruce
name: Cruce de senderos
type: combat            # start, combat, treasure o boss
---
     ^^
   ......
<..........e..>
<....o........>
   ..,,..m.
     vv
```

Leyenda: `' '` vacío (bosque) · `#` árbol · `.` suelo · `,` hierba alta · `m` musgo · `o` roca · `w` agua ·
`^ v < >` puertas (siempre en el borde) · `e` enemigo · `p` inicio · `b` jefe · `c` cofre · `r` runa.

## Reglas (las comprueba `RoomTemplateParser`)

- Las puertas van en el borde de la forma, y todo el suelo tiene que estar conectado.
- Cada tipo exige lo suyo: `start` lleva `p`; `treasure` lleva `c`; `boss` lleva `b`.
- No tiene por qué ser rectangular: usa formas orgánicas, salientes y huecos.
- Diseño (GDD §6): **salas muy decoradas**, con varios interactuables y algún secreto. Si necesitas un elemento
  nuevo (vasija, barril, caseta, altar…), primero amplía la leyenda en `TileKind` y en el parser, con su
  prueba, y después dibuja la sala.

## Comprobar

```bash
dotnet test        # RoomTemplateTests y FloorGeneratorTests cargan todas las salas y 300 semillas
```
En Godot: `-- --goto=sala:<id> --capture=/tmp/sala --at=2` y mira la captura (skill `verificar-en-godot`).

`tools/salas_bosque.py` es el generador con el que se hicieron las salas del Bosque; sirve de ejemplo, pero las
salas nuevas se dibujan a mano o con un script propio. No lo vuelvas a ejecutar sin revisar el diff.

## Textos

Todo nombre o texto visible es una clave (`ENEMY_…`, `ATTACK_…`, `ROOM_…`, `RESOURCE_…`, `PASSIVE_…`, `HINT_…`)
que se añade a los **cuatro** archivos `src/Game/i18n/<idioma>.po` (es, en, pt, fr). `TranslationTests` lo comprueba.
