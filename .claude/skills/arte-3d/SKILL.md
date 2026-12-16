---
name: arte-3d
description: Crear o cambiar el arte de La Última Llama en 3D (modelos de Portadores, enemigos y escenarios, luz por mundo, imágenes de concepto, iconos de habilidad) y mantener el arte 2D heredado mientras dure el paso a 3D. Úsala siempre que haga falta arte nuevo o una imagen de cómo se verá algo.
---

# Arte 3D

## Estilo (GDD §14, decisiones D-025 a D-030)

- **3D renderizado como pixel art**: 480×270, caras planas, paleta limitada, contorno de 1 px y tramado. Si algo
  parece blando o de plastilina, está mal.
- Portadores de unos 32 px de alto a 480×270.

- 3D con cámara cenital fija, elevada unos 57° y alejada como en un MOBA.
- Proporciones realistas (unas 7 cabezas), con siluetas que se lean desde arriba. Nada de cabezones.
- Noche y luz atmosférica: las fuentes de luz forman parte del mundo (farol, runas, setas, velas, lava). Niebla de
  color, sombras, brillo suave y viñeta.
- Paleta por mundo: Bosque verde nocturno con dorado y cian; Ruinas en azul y turquesa; Cripta morada con velas
  cálidas; Fragua negra y naranja.

## Imágenes de concepto (`tools/concepto3d`)

Antes de implementar algo visual grande, enséñale al autor cómo se verá:

1. Añade o cambia la escena en `tools/concepto3d/escenas.html`. Cada escena es una función de `SCENES` que monta
   luces, terreno, props, personajes (`PORTADORES`, `humanoid`), enemigos y HUD.
2. Renderízala en el estilo del juego: `RES=480 CAM=0.68 python3 tools/concepto3d/render.py <escena>`
   (sin `RES` sale en 3D suave, solo para comparar). La imagen sale en `tools/concepto3d/salida/`.
   Retratos de criaturas: `retrato:<id>`.
3. Revisa la imagen (Read). Corrige el brillo quemado, los textos solapados y los personajes que no se leen.
   Después envíala al autor.
4. `tools/concepto3d/prueba-jugable.html` es la prueba jugable en el navegador (cámara, luz y combate).

El render usa SwiftShader, así que el brillo y la luz se ven algo más fuertes que en una GPU real: ajusta a la baja.

## En Godot

- Modelos en `src/Game/art/models/<id>.glb` (glTF binario), con las animaciones dentro y nombres en español:
  `reposo`, `caminar`, `aviso`, `ataque`, `golpe`, `aturdido`, `muerte`.
- Mientras no haya arte final, los prototipos se construyen con mallas sencillas en código (como en las imágenes
  de concepto), en clases de `src/Game/scripts/Actors/` separadas de la lógica.
- Los materiales emisivos y las luces de cada mundo se definen por mundo, no en cada actor.

## Iconos de habilidad

Ahora son pixel art de 16×16, generados con `tools/art/iconos.py`. Según el GDD §14 pasarán a ser ilustraciones a
color (tarea 18). Hasta entonces, cada habilidad nueva sigue necesitando su icono en `src/Game/art/icons/<id>.png`.

## Arte 2D heredado (hasta que termine la tarea 18)

`tools/art/` genera el arte pixel del juego 2D actual: `spr.py` (rejilla → RGBA con contorno), `personajes.py`,
`portadores.py`, `bosque.py` (tiles), `animaciones.py` (hojas) y `retratos.py`. Son deterministas.
No añadas arte 2D nuevo salvo para arreglar algo del juego actual.
