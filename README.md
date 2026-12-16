# La Última Llama

Roguelike de salas en HD-2D (escenario 3D pixelado y personajes en sprites 2D) con cámara cenital fija. Godot 4.8 (.NET) con C#, para PC (Steam), Android e iOS.

| Documento | Qué contiene |
| --- | --- |
| [`docs/diseno/GDD.md`](docs/diseno/GDD.md) | **El diseño del juego: la única fuente de verdad** |
| [`docs/diseno/estado.md`](docs/diseno/estado.md) | Qué está hecho, la deuda y la hoja de ruta |
| [`docs/diseno/decisiones.md`](docs/diseno/decisiones.md) | Registro de decisiones |
| [`docs/arquitectura.md`](docs/arquitectura.md) | Arquitectura, guardado, pruebas y opciones de desarrollo |
| [`docs/flujo-de-trabajo.md`](docs/flujo-de-trabajo.md) | Ramas, commits, PR y versiones |
| [`CLAUDE.md`](CLAUDE.md) y [`.claude/`](.claude) | Instrucciones, skills, agentes y hooks para programar con Claude |

## Requisitos

- **SDK de .NET 10** (LTS, con soporte hasta noviembre de 2028). Un SDK más nuevo también sirve.
- **Godot 4.8, versión .NET**. Si usas otra 4.8.x, cambia `Godot.NET.Sdk/4.8.0` en `src/Game/Game.csproj`.
- Opcional, para regenerar el arte: Python 3 con `numpy` y `Pillow` (`tools/art`).

## Primeros pasos

```bash
dotnet test                 # pruebas de dominio y aplicación (no hace falta Godot)
```

Para jugar: en Godot, «Importar» → `src/Game/project.godot` → Build (Alt+B) → F5.

## Estructura

```
src/Domain          Reglas del juego en C# puro
src/Application     Casos de uso y puertos
src/Infrastructure  Tiendas, guardado, contenido, eventos y semillas
src/Game            Proyecto Godot: escenas, presentación y raíz de composición
tests/              Pruebas xUnit
tools/              Generadores de arte (tools/art) y de salas
docs/               Diseño, arquitectura y flujo de trabajo
.claude/            Skills, agentes y hooks del proyecto
```

## Ramas

`develop → feature/<id>-<descripcion> → PR → develop → main`. Nadie hace commit directo en `main` ni en `develop`.
