# Arquitectura técnica

Godot 4.8 (.NET) con C# 13 sobre .NET 10. Arquitectura limpia con cuatro proyectos y una regla:
**las dependencias solo apuntan hacia dentro.**

```
Game (Godot) ──► Application ──► Domain
     │                ▲
     └──► Infrastructure (implementa los puertos de Application)
```

| Proyecto | Qué contiene | Puede usar | No puede usar |
| --- | --- | --- | --- |
| `src/Domain` | Reglas del juego en C# puro: combate, enemigos y su IA, jugador, salas, generador, expediciones y configuración | Nada más que .NET | Godot, Application, Infrastructure, Game |
| `src/Application` | Casos de uso (`UseCases/`), puertos (`Ports/`) y formato de guardado (`Saves/`) | Domain | Godot, Infrastructure, Game |
| `src/Infrastructure` | Adaptadores: tiendas, guardado JSON, contenido, eventos, reloj y semillas | Application, Domain | Godot, Game |
| `src/Game` | Proyecto Godot: escenas, nodos, interfaz, efectos y raíz de composición | Todo | — |

El hook `.claude/hooks/capas-limpias.mjs` rechaza cualquier edición que rompa esta tabla.

## Principios

- **SOLID.** Una responsabilidad por clase; las extensiones se hacen añadiendo clases, no editando `switch`.
- **Patrones en uso**:
  - *Strategy*: `IAttack`, `IEnemyBrain`.
  - *Chain of Responsibility*: `IComboRule` con `ComboResolver`.
  - *Specification*: `ILoadoutAdviceRule`.
  - *Registro*: `BrainRegistry`, que asocia el id de comportamiento con su cerebro.
  - *Puertos y adaptadores*: `IPurchaseService`, `ISaveRepository`, `ITicketIssuer`, `ISeedSource`, `IClock`.
- **Basado en datos.** El contenido (ataques, enemigos, Portadores, mundos y salas) se describe con datos. El código
  solo se toca cuando aparece una mecánica nueva.
- **Determinismo.** Todo lo aleatorio de una expedición sale de la semilla, mediante `System.Random(seed)` o un
  generador derivado de ella. Nunca se usa `Random.Shared` ni `GD.Randi()` para nada que afecte a la partida
  (mapa, botín, niveles o eventos). Lo puramente visual (partículas, temblores) sí puede ser aleatorio.
- **El dominio decide; Godot dibuja.** Los nodos de `Game` piden decisiones al dominio (`Brain.Think`,
  `CombatResolver`…) y se limitan a moverse, dibujar y reproducir efectos.
- **Raíz de composición única**: `src/Game/Composition/CompositionRoot.cs` es el único sitio que crea
  implementaciones concretas.

## Carpetas de `src/Game`

```
Composition/        Raíz de composición (autoload).
ContentResources/   Recursos de Godot (.tres) para editar contenido en el inspector.
content/worlds/     Salas .room y el contenido de cada mundo.
art/                Sprites, iconos, héroes, fx, ui y fuentes (tools/art).
shaders/            pixel_art.gdshader: filtro de pixel art del escenario 3D.
scripts/Boot/       InputSetup (acciones) y DevCapture (opciones de desarrollo).
scripts/World/      GameRoot (flujo de partida), RoomView, RunState, World3DView y RoomMeshes (presentación 3D), TileAtlas y SpriteSheets.
scripts/Render3D/   MaterialLibrary (materiales PBR por nombre), ModelLibrary y ActorModel (modelos con esqueleto),
                    PlanarReflection (agua) y ColorGrade (LUT).
scripts/Audio/      Sfx (efectos de sonido y ambiente).
scripts/Actors/     PlayerNode y EnemyNode.
scripts/Combat/     AttackVisuals y efectos de combate.
scripts/Ui/         HUD, pantallas superpuestas, selección de Portador, mira y estilo.
```

## Presentación 3D (D-046)

La lógica del juego (salas, colisiones, IA y efectos) sigue en 2D, en píxeles, dentro de `World3DView.Play`, una
SubViewport que no se ve directamente. `World3DView` la enseña así (render Forward+):

1. **Escenario 3D** (`RoomMeshes`, a partir de las casillas de la sala): suelo (`ground.gdshader`), piezas de
   `art/models/props` repetidas con MultiMesh, agua con reflejo planar, runas, cofres y zarzas. Materiales de
   `MaterialLibrary` (sombreador `weathered_pbr` con desgaste procedural).
2. **Actores**: cada `IModelActor` (Portador y enemigos) tiene su `ActorModel` con esqueleto, que lo sigue, mira hacia
   donde mira y reproduce idle/walk y las acciones (attack, cast, hurt, death). El cuerpo 2D se oculta.
3. **Luz y posproceso**: luna direccional con sombras, farol del Portador, SSR, SSAO, sonda de reflejos, bloom,
   niebla volumétrica y gradación de color (`ColorGrade`). Las copas se aclaran alrededor del Portador.
4. **Efectos en el suelo**: la imagen de `Play` proyectada sobre un plano en el suelo, en otra vista.
5. **Pantalla**: barras, niveles y avisos de cada actor en una capa 2D, en la posición proyectada de sus pies.

La escena 3D se pinta a la resolución de la ventana; la interfaz se diseña a 480×270 y se escala (stretch
`canvas_items`). Escala: 1 casilla (16 px) = 1 unidad 3D. `ToWorld`, `ToScreen` y `ToPlay` convierten entre el mundo
2D, el 3D y la pantalla; el ratón apunta con un rayo desde la cámara hasta el suelo.

## Guardado

- `orden.json` (permanente) y `expedicion.json` (se borra al morir), en `user://saves`.
- Cada formato lleva `Version`. **Si cambias un record de `Saves/`, sube `CurrentVersion` y añade el paso de
  migración** en `JsonSaveRepository.MigrateAsync`, con su prueba en `SaveMigrationTests`.
- La escritura es segura: se escribe en un `.tmp` y se renombra.

## Pruebas

- `tests/Domain.Tests` y `tests/Application.Tests` usan xUnit y se ejecutan con `dotnet test`.
- Cada regla del dominio y cada caso de uso nuevo llegan con sus pruebas. Los nombres de las pruebas describen el
  comportamiento en inglés (`Rerolling_the_seed_requires_paying`).
- Las escenas se verifican ejecutando Godot con las opciones de desarrollo y revisando capturas (skill `verificar-en-godot`).

## Opciones de desarrollo (`DevCapture`)

Se pasan tras `--` al ejecutar Godot: `--capture=<carpeta> --at=1,3`, `--autoplay`, `--god`,
`--goto=jefe|tesoro|santuario|sala:<id>`, `--mesa`, `--mouse=x,y` (en 480×270), `--die=2,10` y `--keys=4:interact`.
