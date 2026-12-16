# Estado y hoja de ruta

Qué hay hecho, qué contradice todavía al GDD y qué viene después. Cada tarea tiene un **id**, que es el `<id>`
de su rama: `feature/<id>-<descripcion>`. Se actualiza en la misma PR que cambia el estado.

Leyenda: ✅ hecho · 🟡 parcial · ⬜ pendiente · ⚠️ el código contradice el GDD (hay que corregirlo)

## Hecho

| Área | Estado | Notas |
| --- | --- | --- |
| Arquitectura limpia (Domain, Application, Infrastructure y Game) | ✅ | .NET 10 y Godot 4.8 |
| Presentación HD-2D (escenario 3D pixelado, efectos en el suelo, sprites y mira) | ✅ | `Hd2dView` y `RoomMeshes`; la lógica sigue en 2D |
| Combate: tipos de daño, resistencias, guardia, combos y afinidad | ✅ | |
| Generador de mapas por semilla y salas `.room` de forma libre | ✅ | 13 salas del Bosque |
| Enemigos del Bosque (6) y el Guardián Musgoso con 3 fases | ✅ | |
| Animaciones de Tilo y de los enemigos, y puntería con ratón y stick | ✅ | |
| Barra de herramientas 1–4 con iconos, ataque básico con clic y controles del GDD §4 | ✅ | Falta la pausa (tarea 03) |
| Santuario y Mesa de Ataques | 🟡 | Funciona, pero elige entre habilidades fijas, no entre las conseguidas en la partida |
| Flujo de partida: elegir Portador, semilla guardada, reintentar o reiniciar | ✅ | |
| Muerte y pago (tienda de prueba) y tickets | ✅ | Faltan las tiendas reales |
| Guardado en JSON con migraciones (v1 → v2) | ✅ | |

## Deuda: el código contradice el GDD

| Id | Contradicción | Decisión |
| --- | --- | --- |
| 01 | ⚠️ Hay Portadores bloqueados como «Próximamente» | D-016 |
| 03 | ⚠️ No hay pausa | D-018 |
| 04 | ⚠️ El menú de muerte dice «Conservas todo lo aprendido» | D-022 |
| 05 | ⚠️ Cada enemigo del Bosque tiene una sola forma de vencerlo | D-023 |
| 08 | ⚠️ Los Portadores del código son Tilo, Brena, Ix, Nox y Maela, no Aegis, Selene, Hollow, Wren y Ash | D-033 |
| 09 | ⚠️ Los textos del juego están escritos en el código, en español | D-035 |
| 06 | ⚠️ Hay aleatoriedad fuera de la semilla: la posición de los esbirros invocados usa `GD.RandRange` | D-015 |
| 10 | ⚠️ La interfaz usa la fuente pixel Press Start 2P dibujada a 480×270, no una serif y una sans a resolución nativa | D-028, GDD §14 |

## Propuestas pendientes de aprobar

- Ninguna. El bestiario oscuro en 3D se descartó (D-036).

## Hoja de ruta (en orden)

Orden: 18 (paso a HD-2D), 19 (enemigos), 01 (Portadores) y después el resto.

| Id | Tarea | Rama | Estado |
| --- | --- | --- | --- |
| 00 | Estructura de `.claude`, documento de diseño único y flujo de ramas | `feature/00-claude-setup` | ✅ |
| 18 | **Paso a HD-2D** en Godot: escenario 3D pixelado a 480×270 (caras planas, paleta, contorno y tramado) a partir de los `.room`, cámara cenital fija, luz y niebla, efectos proyectados en el suelo, sprites nítidos por encima del filtro y mira en el suelo | `feature/18-paso-a-hd2d` | ✅ Los sprites nuevos llegan con las tareas 19 y 01, y la interfaz nueva queda como deuda 10 |
| 19 | **Enemigos HD-2D**: rediseño del bestiario del Bosque y su jefe como sprites, a escala (D-032), con al menos dos formas de vencer a cada uno (D-023); propuesta para el autor antes de implementar | `feature/19-enemigos-hd2d` | ⬜ |
| 01 | Los cinco Portadores jugables (Aegis, Selene, Hollow, Wren y Ash): recurso, pasiva, ataque básico, 4 habilidades base y sprites animados en 4 direcciones. Sprites de concepto en `tools/art/heroes.py` | `feature/01-portadores` | 🟡 concepto aprobado |
| 20 | Localización: archivos de traducción y los cuatro idiomas (ES, EN, PT, FR) | `feature/20-idiomas` | ⬜ |
| 02 | Barra de herramientas 1–4 con iconos, ataque básico con clic y HUD compacto | `feature/02-barra-habilidades` | ✅ Tilo. Los iconos pasarán a ser ilustraciones a color en la tarea 18 |
| 03 | Menú de pausa: reordenar la barra, ajustes y guardar y salir | `feature/03-pausa` | ⬜ |
| 04 | Botín al azar por semilla, rarezas, pérdida al morir y Códice | `feature/04-botin-y-codice` | ⬜ |
| 05 | Segunda solución para cada enemigo del Bosque y pista al azar | `feature/05-dos-soluciones` | ⬜ |
| 06 | Salas decoradas con interactuables (rompibles, entorno, altares, notas y secretos) | `feature/06-salas-vivas` | ⬜ |
| 07 | Casetas en las que se entra, con su interior | `feature/07-casetas` | ⬜ |
| 08 | PNJ con duelos 1 contra 1 y objetos exclusivos | `feature/08-duelos-pnj` | ⬜ |
| 09 | Salas de evento y secretas, y estructura de mapa más variada | `feature/09-eventos-y-secretos` | ⬜ |
| 10 | Sonido y música | `feature/10-audio` | ⬜ |
| 11 | Tiendas reales (Steam, Google Play y App Store) y servidor de tickets | `feature/11-tiendas` | ⬜ |
| 12 | Controles táctiles para móvil | `feature/12-tactil` | ⬜ |
| 13 | Mundos 2 a 4 | `feature/13-…` | ⬜ |

### Técnicas (sin orden fijo)

| Id | Tarea | Estado |
| --- | --- | --- |
| 14 | `GodotContentCatalog`: cargar el contenido desde `.tres` en lugar de `PrototypeContent` | ⬜ |
| 15 | Búsqueda de caminos para los enemigos (ahora persiguen en línea recta) | ⬜ |
| 16 | Pruebas de escenas con GdUnit4 | ⬜ |
| 17 | Exportación: incluir `*.room` en el filtro de archivos que no son recursos | ⬜ |
