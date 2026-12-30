---
name: arte-3d
description: Crear o cambiar el arte 3D realista de La Última Llama (modelos con esqueleto y animaciones, piezas del escenario, texturas PBR, materiales, iluminación, efectos de sonido e iconos). Úsala siempre que haga falta arte nuevo o una imagen de cómo se verá algo.
---

# Arte 3D realista (GDD §14, D-046)

Todo el arte se genera con código desde el repositorio: nada se pinta a mano ni se descarga.

## Herramientas

| Script | Qué hace |
| --- | --- |
| `tools/modelos3d/texturas.py` (python3 + numpy) | Juegos PBR tileables en `src/Game/art/pbr/<material>_{albedo,normal,rough}.png` |
| `tools/modelos3d/kit.py` (bpy) | Kit de Blender: `Body` (grafo de articulaciones → malla Skin + esqueleto + pesos), accesorios (`box`, `cyl`, `cone`, `sphere`, `ico`, `crystal`, `torus`, `plane_strip`), `Clip` para animar y la exportación a glb |
| `tools/modelos3d/personajes.py` (bpy) | Portadores, las 3 formas de cada criatura y El Rey Ciervo en `src/Game/art/models/<id>.glb`, con idle, walk, attack, cast, hurt y death |
| `tools/modelos3d/escenario.py` (bpy) | Piezas del escenario en `src/Game/art/models/props/<id>.glb` (una malla por pieza) |
| `tools/audio/sonidos.py` (python3 + numpy) | Efectos de sonido originales en `src/Game/audio/sfx/<id>.wav` |
| `tools/art/iconos.py` | Iconos de habilidad de 16×16 en `src/Game/art/icons/` |

Blender como módulo: `python3 -m venv /opt/bpyenv && /opt/bpyenv/bin/pip install bpy numpy`, y después
`/opt/bpyenv/bin/python tools/modelos3d/personajes.py [id ...]`.

## Materiales

- En Blender un material solo lleva un **nombre**: `textura[__rrggbb][__emit][__cut]` (p. ej. `steel__a8b4c8`,
  `crystal__8a4ad8__emit`, `leaves__cut`). `Render3D/MaterialLibrary.cs` lo convierte en el material PBR del juego
  (sombreador `weathered_pbr`, triplanar, sin UVs): el color recolorea el detalle de la textura, `emit` brilla con
  bloom y `cut` recorta hojas por transparencia.
- En el escenario el mismo sombreador añade **desgaste**: musgo arriba, mugre abajo, humedad. El suelo usa
  `ground.gdshader`, pintado por color de vértice (camino, musgo vivo, humedad).
- El agua usa `water.gdshader` con el **reflejo planar** de `Render3D/PlanarReflection.cs`.

## Personajes

1. Cuerpo como grafo de articulaciones con radio (`biped`, `quadruped` o propio). Mira a -Y, Z arriba, 1 unidad = 1
   casilla. Los huesos son los segmentos del grafo.
2. Accesorios pegados a un hueso con `b.attach(objeto, "hueso")`.
3. Animaciones con `Clip` (rotación sobre ejes del esqueleto, posición, `wave` y `bob` para bucles). Las de bucle
   acaban en `_loop`.
4. El juego carga el modelo por su id (`ENEMY_FATUO_2` → `fatuo_2`); sin glb, avisa en el registro.

## Comprobar

`verificar-en-godot` con `--rendering-driver vulkan` (Forward+). Opciones útiles: `--galeria[=heroes|criaturas]`,
`--zoom=0.5`, `--sin-dialogos`. En la máquina sin GPU cada captura tarda minutos: pide pocas y a 1280×720.
