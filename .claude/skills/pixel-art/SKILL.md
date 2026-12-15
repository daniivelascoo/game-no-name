---
name: pixel-art
description: Crear o cambiar el arte pixel de La Última Llama (sprites, hojas de animación, tiles, iconos de habilidades, efectos e interfaz) con los scripts de tools/art. Úsala siempre que haga falta arte nuevo en el juego.
---

# Pixel art

## Estilo (GDD §14)

- Retro moderno: contorno oscuro de 1 px, sombreado en 3 tonos por color, brillos puntuales y paleta limitada por mundo.
- Tamaños: Portadores en fotogramas de 18×20; enemigos pequeños de 16 a 18 px; grandes de unos 26 px; jefes de unos 34 px;
  tiles de 16×16; iconos de habilidad de 16×16.
- Animaciones de al menos 4 fotogramas para caminar, y respiración en reposo.

## Herramientas (`tools/art/`, Python 3 con numpy y Pillow)

| Script | Qué hace |
| --- | --- |
| `spr.py` | `native(grid, paleta)`: convierte una rejilla de caracteres en RGBA con contorno, sombreado y brillo. `full(grid, espejo)`: completa sprites simétricos |
| `personajes.py` | Rejillas y paletas de Tilo (`HERO1`–`HERO4`), los enemigos (`E`) y los jefes (`BOSS`) |
| `portadores.py` | Rejillas y paletas de Brena, Ix, Nox y Maela (`NEW`) |
| `bosque.py` | Atlas de tiles del Bosque, sprites sueltos, fx e interfaz |
| `animaciones.py` | Hojas de animación de Tilo (4 direcciones) y de los enemigos |
| `retratos.py` | Retratos de los Portadores para la selección |

Se ejecutan desde cualquier carpeta (`python3 tools/art/animaciones.py`) y escriben en `src/Game/art/`.
**Son deterministas**: si al ejecutarlos cambia algún PNG que no querías tocar, revisa el diff antes del commit.

## Pasos

1. Dibuja la rejilla (un carácter por píxel y una letra por color en la paleta) en el script que corresponda.
2. Ejecuta el script y monta una hoja de contacto ampliada (`Image.resize(..., Image.NEAREST)`) para revisarla con Read.
3. Importa en Godot (`godot --headless --path src/Game --import`) y comprueba el sprite en el juego (skill `verificar-en-godot`).
4. Haz el commit del script y de los PNG juntos (`art: …`). Los `.import` los genera Godot; súbelos también.
