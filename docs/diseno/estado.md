# Estado y hoja de ruta

Qué hay hecho, qué contradice todavía al GDD y qué viene después. Cada tarea tiene un **id**, que es el `<id>`
de su rama: `feature/<id>-<descripcion>`. Se actualiza en la misma PR que cambia el estado.

Leyenda: ✅ hecho · 🟡 parcial · ⬜ pendiente · ⚠️ el código contradice el GDD (hay que corregirlo)

## Hecho

| Área | Estado | Notas |
| --- | --- | --- |
| Arquitectura limpia (Domain, Application, Infrastructure y Game) | ✅ | .NET 10 y Godot 4.8 |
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
| 01 | ⚠️ Brena, Ix, Nox y Maela están bloqueados como «Próximamente» | D-016 |
| 03 | ⚠️ No hay pausa | D-018 |
| 04 | ⚠️ El menú de muerte dice «Conservas todo lo aprendido» | D-022 |
| 05 | ⚠️ Cada enemigo del Bosque tiene una sola forma de vencerlo | D-023 |
| 06 | ⚠️ Hay aleatoriedad fuera de la semilla: la posición de los esbirros invocados usa `GD.RandRange`, y la decoración de `RoomView` usa `string.GetHashCode()`, que cambia en cada ejecución | D-015 |

## Hoja de ruta (en orden)

| Id | Tarea | Rama | Estado |
| --- | --- | --- | --- |
| 00 | Estructura de `.claude`, documento de diseño único y flujo de ramas | `feature/00-claude-setup` | ✅ |
| 01 | Los cinco Portadores jugables: recurso, pasiva, ataque básico y 4 habilidades base, con sprites y animaciones | `feature/01-portadores` | ⬜ |
| 02 | Barra de herramientas 1–4 con iconos, ataque básico con clic y HUD compacto | `feature/02-barra-habilidades` | ✅ Tilo; los básicos y los iconos de los demás Portadores llegan con la tarea 01 |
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
