---
name: nuevo-enemigo
description: Añadir un enemigo o un jefe a La Última Llama (familia con tres formas por nivel, comportamiento de IA, sprites animados y pruebas). Úsala para crear o rediseñar enemigos de cualquier mundo.
---

# Nuevo enemigo

## Requisitos de diseño (GDD §5 y §6)

- Propio del mundo y con su historia: **no** es un recoloreado de otro.
- **Tres formas** que cubren los niveles 1–19, 20–39 y 40–60 sin huecos; cada forma es más temible.
- **Al menos dos formas de vencerlo** (D-023). Escríbelas antes de programar; cada una es una pista posible del menú de muerte.
- **Avisa** antes de cada ataque fuerte (pose `aviso`: se hincha y aparece «!»).
- Los jefes tienen fases, arena propia (`type: boss` en su `.room`) y barra de jefe.

## Pasos

1. **Datos** en `src/Infrastructure/Content/PrototypeContent.cs`: un `EnemyFamilyId` y un `new EnemyFamily(id, nombre, [EnemyForm…])`.
   Cada `EnemyForm` tiene su nombre, `LevelRange`, vida y guardia (base y por nivel), `Resistances`, el id de
   comportamiento y sus estados. Añade la familia a `Families` del `WorldDefinition` de su mundo.
2. **Comportamiento** en `src/Domain/Ai/`: una clase que herede de `BrainBase` (o que implemente `IEnemyBrain`)
   y devuelva `EnemyIntent` (velocidad, pose, acciones como `FireProjectile`, `SporeCloud`, `RootSpikes` o
   `SpawnMinions`, y daño por contacto). Toda su aleatoriedad usa el `seed` que recibe.
   Regístrala en `BrainRegistry.Default()` con un id en snake_case en español (`"embiste"`).
3. **Reacciones al golpe** (voltearse, reflejar, regenerarse): en el cerebro, mediante `IncomingHit` y
   `EnemyCombat.Strike`, no en Godot.
4. **Pista** del menú de muerte: añade sus soluciones a `HintFor` en `GameRoot` (máximo 38 caracteres cada una).
5. **Arte** con la skill `arte-3d`: sprite HD-2D a escala del Portador (pequeño 0,6, mediano 0,9 y grande 1,3; D-032),
   con las animaciones de reposo, caminar, aviso, ataque, golpe, aturdido y muerte.
   Hasta que termine la tarea 18 (paso a HD-2D), el juego usa los sprites 2D de `EnemyNode.Sprites`.
6. **Pruebas**:
   - `tests/Domain.Tests/AiTests.cs`: cada forma de vencerlo funciona (por ejemplo, voltear → expuesto → recibe daño).
   - `ContentValidationTests` ya comprueba que los comportamientos estén registrados y que las formas no tengan huecos.
7. **Verifica** en Godot con `--goto=sala:<id>` o `--autoplay --god` (skill `verificar-en-godot`).

## Textos

Todo nombre o texto visible es una clave (`ENEMY_…`, `ATTACK_…`, `ROOM_…`, `RESOURCE_…`, `PASSIVE_…`, `HINT_…`)
que se añade a los **cuatro** archivos `src/Game/i18n/<idioma>.po` (es, en, pt, fr). `TranslationTests` lo comprueba.
