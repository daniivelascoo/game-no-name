---
name: arte-3d
description: Crear o cambiar el arte HD-2D de La Última Llama (escenarios 3D renderizados como pixel art, sprites 2D de Portadores y enemigos, imágenes de concepto e iconos de habilidad). Úsala siempre que haga falta arte nuevo o una imagen de cómo se verá algo.
---

# Arte HD-2D

## Estilo (GDD §14, decisiones D-029 a D-036)

- **HD-2D**, como en *Octopath Traveler*: escenarios en **3D renderizados como pixel art** y personajes y enemigos
  como **sprites 2D dibujados a mano**.
- Escenario a 480×270 con escala entera: caras planas, paleta limitada, contorno de 1 px y tramado suave. Si algo
  parece blando o de plastilina, está mal.
- Sprites nítidos, sin tramado, alineados a la rejilla de 480×270. Los Portadores miden unos 27 px; los enemigos
  van a escala (0,6, 0,9 y 1,3 veces el Portador) y solo los jefes son claramente más grandes.
- Paleta de los Portadores: azul noche, índigo y violeta, con un acento propio y magia que brilla. Las referencias
  del autor son un caballero estelar con escudo de galaxia, una maga de cristal y un mago encapuchado. Son imágenes
  de stock: se usan solo como inspiración, nunca se copian.

## Sprites (`tools/art`, Python 3 con numpy y Pillow)

| Script | Qué hace |
| --- | --- |
| `spr.py` | `native(rejilla, paleta)`: convierte una rejilla de caracteres en RGBA, con contorno y sombreado de 3 tonos |
| `heroes.py` | Sprites de frente de los Portadores (Aegis, Selene, Hollow, Wren y Ash) en `src/Game/art/heroes/<id>.png` (retrato de la selección) y una lámina en `tools/art/salida/` |
| `heroes_anim.py` | Hojas de animación de los Portadores (`<id>_sheet.png`): frente, espalda y lado, en reposo y andando |
| `enemigos.py`, `formas.py` | Bestiario del Bosque: 3 formas por familia y el jefe, con sus hojas de animación en `src/Game/art/enemies/` |
| `iconos.py` | Iconos de habilidad de 16×16 en `src/Game/art/icons/` (dibujados o teñidos a partir de otro) |
| `personajes.py`, `bosque.py` | Tiles 2D heredados del Bosque (el escenario ya es 3D; quedan como referencia) |

Cómo dibujar un sprite:
1. Una rejilla en la que cada carácter es un píxel y cada letra, un color de la paleta. Un color con tres tonos
   (oscuro, medio, claro) recibe sombreado automático; uno de un solo tono, como el cian de una veta, brilla plano.
2. Silueta primero: tiene que leerse a 1× desde la cámara cenital. Después, los detalles de acento y la magia.
3. Ejecuta el script y revisa la lámina ampliada con Read. Es determinista: si cambia un PNG que no querías tocar,
   revisa el diff.

## Imágenes de concepto (`tools/concepto3d`)

1. Escenas en `escenas.html` (funciones de `SCENES`). Los sprites se colocan con `heroSprite(id, x, z, flip, escala)`
   y se dibujan por encima del filtro de pixel art, como hará el motor.
2. Render en el estilo del juego: `ANCHO=1920 RES=480 CAM=0.82 python3 tools/concepto3d/render.py <escena>`
   (480×270 ampliado ×4, con los Portadores a unos 27 px). La salida va a `tools/concepto3d/salida/`.
3. Revisa la imagen y envíala al autor. SwiftShader exagera el brillo: ajústalo a la baja.

## En Godot (tarea 18)

- Escenario 3D en un SubViewport de 480×270 con el filtro de pixel art y escalado entero a la ventana.
- Sprites en `Sprite3D` (o en una capa 2D por encima del SubViewport), con filtro nearest, alineados a la rejilla y
  sin el filtro de tramado.
- Interfaz a resolución nativa, por encima de todo.
