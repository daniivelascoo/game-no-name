# La Última Llama

Roguelike 2D de salas con estética pixel art y acabado moderno. Godot 4 (.NET) con C#, para PC (Steam), Android e iOS.

El diseño del juego y la arquitectura están en dos documentos aparte: «Documento de diseño del juego» y «Arquitectura técnica del juego».

## Requisitos

- .NET SDK 8
- Godot 4.3 o posterior, **versión .NET** (con soporte de C#). Si usas otra versión, cambia `Godot.NET.Sdk/4.3.0` en `src/Game/Game.csproj` para que coincida.

## Estructura

```
src/
  Domain/          Reglas del juego en C# puro. Sin Godot.
  Application/     Casos de uso y puertos (interfaces de servicios externos).
  Infrastructure/  Implementaciones: tiendas, guardado, contenido, eventos.
  Game/            Proyecto Godot: escenas, presentación y raíz de composición.
tests/
  Domain.Tests/       Combate, combinaciones, guardia, formas por nivel, configuración.
  Application.Tests/  Muerte, pago, tickets, Mesa de Ataques y validación del contenido.
```

Las dependencias solo apuntan hacia dentro: `Game` → `Application` → `Domain`, e `Infrastructure` implementa los puertos de `Application`. El proyecto `Domain` no tiene referencia a Godot, así que el compilador impide usarlo por error.

## Primeros pasos

Ejecutar las pruebas (no hace falta Godot):

```
dotnet test
```

Abrir el juego: en Godot, «Importar» y elegir `src/Game/project.godot`. La primera vez, pulsa «Build» para compilar el C#.

## Qué hay hecho

- **Combate**: tipos de daño, resistencias e inmunidades, afinidad del mundo, barra de guardia y las seis combinaciones del diseño (Electrocutado, Congelado, Hecho añicos, Explosión, Quebradizo y Expuesto).
- **Enemigos**: familias con formas por rango de nivel (1–19, 20–39, 40–60). Comprueban que no haya huecos y escalan vida y guardia con el nivel.
- **Mesa de Ataques**: 4 huecos con intercambio, definitivo, reliquias, pociones y avisos según el mundo («Sin Impacto…»).
- **Expedición y muerte**: resumen, la primera expedición gratis, tickets de pago que se consumen al empezar y recuperación de compras sin entregar.
- **Guardado** en JSON con versión y escritura segura (no queda a medias si se corta).
- **Contenido del Bosque** en código (`PrototypeContent`) y recursos de Godot listos para editarlo en el inspector (`AttackResource`, `EnemyFamilyResource`).
- **Raíz de composición** que elige la tienda según la plataforma.

## Qué falta (siguiente fase)

- [ ] Adaptadores reales de Steam, Google Play y App Store (ahora lanzan `NotImplementedException`).
- [ ] Servidor de tickets: validar recibos con cada tienda y firmar tickets. `FakeTicketIssuer` lo imita en desarrollo.
- [ ] `GodotContentCatalog`: cargar los `.tres` de `content/` en lugar de `PrototypeContent`.
- [ ] Escenas: sala del Bosque, Santuario, Umbral, Mesa de Ataques y pantalla de muerte.
- [ ] Comportamientos de enemigos (máquinas de estados) y fases de jefes.
- [ ] Pruebas de escenas con GdUnit4.

## Cómo añadir contenido

- **Ataque nuevo**: un `AttackResource` en `content/`. Solo hace falta código si su efecto no se puede describir con datos (en ese caso, una clase nueva que implemente `IAttack`).
- **Combinación nueva**: una clase que implemente `IComboRule`, añadida a `ComboResolver.Default()`.
- **Mundo nuevo**: su carpeta en `content/worlds/`, sus familias de enemigos (tres formas cada una), su afinidad y sus avisos para la Mesa. Las pruebas de contenido avisan si falta algo.

## Normas

- Nullable activado y avisos tratados como errores en las capas de C# puro.
- El código va en inglés; los textos que ve el jugador y los comentarios, en español.
- Cada regla nueva del dominio llega con su prueba.
