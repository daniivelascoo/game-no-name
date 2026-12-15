# La Última Llama

Roguelike 2D de salas con estética pixel art y acabado moderno. Godot 4 (.NET) con C#, para PC (Steam), Android e iOS.

El diseño del juego y la arquitectura están en dos documentos aparte: «Documento de diseño del juego» y «Arquitectura técnica del juego».

## Requisitos

- **SDK de .NET 10** (versión LTS, con soporte hasta noviembre de 2028). Un SDK más nuevo (por ejemplo, .NET 11) también sirve: `global.json` acepta la 10 o posterior.
- **Godot 4.8, versión .NET** (con soporte de C#). Si usas otra versión de Godot 4.8.x, cambia `Godot.NET.Sdk/4.8.0` en `src/Game/Game.csproj` para que coincida.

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

Abrir el juego: en Godot, «Importar» y elegir `src/Game/project.godot`. La primera vez, pulsa «Build» para compilar el C#, y después F5 para jugar.

## Controles

| Acción | Teclado | Mando |
| --- | --- | --- |
| Moverse | WASD o flechas | Stick izquierdo |
| Apuntar (Tilo mira y ataca hacia ahí) | Ratón | Stick derecho |
| Ataques 1–4 | Clic izquierdo, clic derecho, Q, R (también J, K, L, I) | X, A, B, Y |
| Esquivar | Espacio | RB |
| Interactuar (cofre, Mesa, pagar) | E | LB |
| Ir al Santuario / volver | Mantener F (2 s) en una sala despejada | Select |
| Mapa grande | Mantener Tab | Start |

## Flujo de partida

1. Primera partida (gratis): **Elige a tu Portador** y empieza la expedición. Ahí se crea la semilla del mapa.
2. Al morir, el menú de muerte ofrece dos opciones, las dos de pago (0,99 €):
   - **Reintentar · misma semilla**: el mismo mapa, desde cero.
   - **Reiniciar semilla**: un mapa nuevo. Es el único sitio donde cambia la semilla.
3. Tras pagar se vuelve a elegir Portador y se empieza desde cero.

La semilla se guarda: si cierras el juego en el menú de muerte o tras pagar, al volver sigue siendo la misma.
Una expedición a medias se continúa al abrir el juego sin pagar. Por ahora solo Tilo es jugable;
Brena, Ix, Nox y Maela aparecen como «Próximamente».

## Cómo se juega el Bosque Umbrío

- Cada expedición genera un mapa nuevo de 12 salas a partir de una semilla: sala inicial, salas de combate, una de tesoro y la arena del Guardián en el callejón más lejano.
- Las puertas se cierran con zarzas hasta despejar la sala.
- Los enemigos suben de nivel con la distancia a la salida y con cada expedición, y cambian de forma cada 20 niveles. Cada forma tiene su defensa:
  - El Escarabajo Verde es inmune a Corte, pero el Impacto lo voltea.
  - La Seta Agria para los golpes de frente.
  - El Rey Moho se regenera sobre el musgo hasta que lo quemas.
  - El Cornudo embiste y se aturde si choca contra un muro.
  - El Rúnico refleja un elemento que va cambiando.
- El Guardián Musgoso tiene 3 fases. En la segunda, sus runas lo protegen hasta que las apagas con la Lanza de luz.
- Al morir verás el resumen, una pista para vencer al enemigo que te derrotó y el pago para reavivar la llama. Si cierras el juego a mitad de una expedición, al volver la continúas con el mismo mapa.

## Qué hay hecho

- **Combate**: tipos de daño, resistencias e inmunidades, afinidad del mundo, barra de guardia y las seis combinaciones del diseño (Electrocutado, Congelado, Hecho añicos, Explosión, Quebradizo y Expuesto).
- **Enemigos**: familias con formas por rango de nivel (1–19, 20–39, 40–60). Comprueban que no haya huecos y escalan vida y guardia con el nivel.
- **Mesa de Ataques**: 4 huecos con intercambio, definitivo, reliquias, pociones y avisos según el mundo («Sin Impacto…»).
- **Expedición y muerte**: resumen, la primera expedición gratis, tickets de pago que se consumen al empezar y recuperación de compras sin entregar.
- **Guardado** en JSON con versión y escritura segura (no queda a medias si se corta).
- **Contenido del Bosque** en código (`PrototypeContent`) y recursos de Godot listos para editarlo en el inspector (`AttackResource`, `EnemyFamilyResource`).
- **Raíz de composición** que elige la tienda según la plataforma.
- **Mundo 1 jugable**: 13 salas con forma libre, generador de mapas, los seis enemigos del Bosque con su comportamiento, el Guardián Musgoso, Santuario con Mesa de Ataques, interfaz con minimapa, luces 2D y pantalla de muerte con pago.

## Qué falta (siguiente fase)

- [ ] Adaptadores reales de Steam, Google Play y App Store (ahora lanzan `NotImplementedException`).
- [ ] Servidor de tickets: validar recibos con cada tienda y firmar tickets. `FakeTicketIssuer` lo imita en desarrollo.
- [ ] `GodotContentCatalog`: cargar los `.tres` de `content/` en lugar de `PrototypeContent`.
- [ ] Pantalla del Umbral para elegir Portador (ahora se juega siempre con Tilo).
- [ ] Animaciones de los sprites (ahora: balanceo, giro y tintes de estado), sonido y música.
- [ ] Búsqueda de caminos para los enemigos (ahora persiguen en línea recta y se deslizan por los obstáculos).
- [ ] Controles táctiles para móvil.
- [ ] Reliquias, pociones y recompensas del cofre (ahora el cofre cura).
- [ ] Pruebas de escenas con GdUnit4.
- [ ] Al exportar, incluir `*.room` en el filtro de archivos no recursos (Proyecto › Exportar › Recursos).

## Cómo añadir contenido

- **Ataque nuevo**: un `AttackResource` en `content/`. Solo hace falta código si su efecto no se puede describir con datos (en ese caso, una clase nueva que implemente `IAttack`).
- **Combinación nueva**: una clase que implemente `IComboRule`, añadida a `ComboResolver.Default()`.
- **Mundo nuevo**: su carpeta en `content/worlds/`, sus familias de enemigos (tres formas cada una), su afinidad y sus avisos para la Mesa. Las pruebas de contenido avisan si falta algo.
- **Sala nueva**: un archivo `.room` en `content/worlds/<mundo>/rooms/`. La forma se dibuja con caracteres y no tiene por qué ser rectangular:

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

  `' '` bosque · `#` árbol · `.` suelo · `,` hierba alta · `m` musgo · `o` roca · `w` agua · `^ v < >` puertas (en el borde) · `e` enemigo · `p` inicio · `b` jefe · `c` cofre · `r` runa.
  Al cargarla se comprueba que las puertas estén en el borde, que todo el suelo esté conectado y que la sala tenga lo que exige su tipo.

## Herramientas de desarrollo

Argumentos al arrancar, después de `--` (por ejemplo `godot --path src/Game -- --goto=jefe --god`):

| Argumento | Qué hace |
| --- | --- |
| `--goto=jefe`, `--goto=tesoro`, `--goto=santuario` | Salta a esa sala |
| `--goto=sala:<id>` | Muestra cualquier plantilla de sala, útil para diseñarlas |
| `--god` | El jugador no pierde vida |
| `--autoplay` | Tilo va solo hacia los enemigos y ataca |
| `--mesa` | Abre la Mesa de Ataques |
| `--die=2,10` | Mata a Tilo en esos segundos (prueba la muerte y el reinicio) |
| `--keys=4:interact,5:move_down` | Pulsa esas acciones en esos segundos |
| `--mouse=x,y` | Fija el ratón en ese punto de la pantalla (384×216) para probar la puntería |
| `--capture=<carpeta> --at=1,3,6` | Hace capturas en esos segundos y cierra |

## Normas

- Nullable activado y avisos tratados como errores en las capas de C# puro.
- El código va en inglés; los textos que ve el jugador y los comentarios, en español.
- Cada regla nueva del dominio llega con su prueba.
