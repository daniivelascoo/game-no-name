# Estado y hoja de ruta

Qué hay hecho, qué contradice todavía al GDD y qué viene después. Cada tarea tiene un **id**, que es el `<id>`
de su rama: `feature/<id>-<descripcion>`. Se actualiza en la misma PR que cambia el estado.

Leyenda: ✅ hecho · 🟡 parcial · ⬜ pendiente · ⚠️ el código contradice el GDD (hay que corregirlo)

## Hecho

| Área | Estado | Notas |
| --- | --- | --- |
| Arquitectura limpia (Domain, Application, Infrastructure y Game) | ✅ | .NET 10 y Godot 4.8 |
| Presentación 3D (`World3DView` y `RoomMeshes`); la lógica sigue en 2D y los efectos se proyectan en el suelo | ✅ | D-046 |
| Combate: tipos de daño, resistencias, guardia, combos y afinidad | ✅ | |
| Generador de mapas por semilla y salas `.room` de forma libre | ✅ | 13 salas del Bosque |
| Bestiario del Bosque en HD-2D: 6 familias con 3 formas y El Rey Ciervo con 3 fases | ✅ | Dos formas de vencer a cada uno (D-023, D-037) |
| Animaciones de Tilo y de los enemigos, y puntería con ratón y stick | ✅ | |
| Barra de herramientas 1–4 con iconos, ataque básico con clic y controles del GDD §4 | ✅ | Falta la pausa (tarea 03) |
| Santuario y Mesa de Ataques | 🟡 | Funciona, pero elige entre habilidades fijas, no entre las conseguidas en la partida |
| Flujo de partida: elegir Portador, semilla guardada, reintentar o reiniciar | ✅ | |
| Muerte y pago (tienda de prueba) y tickets | ✅ | Faltan las tiendas reales |
| **3D realista** (D-046): escenario y 24 modelos con esqueleto y animaciones, PBR, desgaste, reflejos, bloom, niebla volumétrica, gradación de color y sonido | ✅ | Ver GDD §14 |
| Textos en cuatro idiomas (`src/Game/i18n/*.po`) con prueba de coherencia | ✅ | D-044 |
| Los cinco Portadores jugables con recurso, pasiva, básico, 4 habilidades y sprites animados en 4 direcciones | ✅ | D-039 |
| Guardado en JSON con migraciones (v1 → v4) | ✅ | v3: Portadores retirados; v4: diálogos vistos |
| Diálogos de la historia (introducción y nacimiento de Lumen) | ✅ | D-045 |

## Deuda: el código contradice el GDD

| Id | Contradicción | Decisión |
| --- | --- | --- |
| 03 | ⚠️ No hay pausa | D-018 |
| 04 | ⚠️ El menú de muerte dice «Conservas todo lo aprendido» | D-022 |
| 06 | ⚠️ Hay aleatoriedad fuera de la semilla: la posición de los esbirros invocados usa `GD.RandRange` | D-015 |
| 10 | ⚠️ La interfaz usa la fuente pixel Press Start 2P dibujada a 480×270, no una serif y una sans a resolución nativa | D-028, GDD §14 |

## Propuestas pendientes de aprobar

- Ninguna.

## Hoja de ruta (en orden)

Orden: 18, 19, 01, 21, 20 y 24 hechas; siguen 22 y 23 (Lumen), 03 (pausa) y el resto.

| Id | Tarea | Rama | Estado |
| --- | --- | --- | --- |
| 00 | Estructura de `.claude`, documento de diseño único y flujo de ramas | `feature/00-claude-setup` | ✅ |
| 18 | **Paso a HD-2D** en Godot: escenario 3D pixelado a 480×270 (caras planas, paleta, contorno y tramado) a partir de los `.room`, cámara cenital fija, luz y niebla, efectos proyectados en el suelo, sprites nítidos por encima del filtro y mira en el suelo | `feature/18-paso-a-hd2d` | ✅ Los sprites nuevos llegan con las tareas 19 y 01, y la interfaz nueva queda como deuda 10 |
| 19 | **Enemigos HD-2D**: rediseño del bestiario del Bosque y su jefe como sprites, a escala (D-032), con al menos dos formas de vencer a cada uno (D-023) | `feature/19-enemigos-hd2d` | ✅ D-037 y D-038 |
| 01 | Los cinco Portadores jugables (Aegis, Selene, Hollow, Wren y Ash): recurso, pasiva, ataque básico, 4 habilidades base y sprites animados en 4 direcciones. Sprites en `tools/art/heroes.py` y `heroes_anim.py` | `feature/01-portadores` | ✅ D-039. Las metas de cada uno llegan con la historia |
| 21 | Historia de Lumen en el GDD (§13) y farol de campaña de Ash | `feature/21-historia-lumen` | ✅ D-040 a D-043 |
| 22 | **Lumen aliado**: aparece al romper el corazón del primer jefe, flota, ilumina y lucha a tu lado; cambia de forma | `feature/22-lumen-aliado` | ⬜ |
| 23 | **Dependencia y recuerdo**: pedir ayuda, barra de dependencia, casillas que Lumen se queda y salas para recordar | `feature/23-dependencia` | ⬜ |
| 24 | **Diálogos** con PNJ y con Lumen, sobre los archivos de traducción | `feature/24-dialogos` | ✅ D-045. Introducción y nacimiento de Lumen; los PNJ llegan con la tarea 08 |
| 25 | **Jefe final y finales**: la copia del Portador y la elección (juntos o apagarla) | `feature/25-finales` | ⬜ |
| 20 | Localización: archivos de traducción y los cuatro idiomas (ES, EN, PT, FR) | `feature/20-idiomas` | ✅ D-044. El selector de idioma llega con la pausa (03) |
| 02 | Barra de herramientas 1–4 con iconos, ataque básico con clic y HUD compacto | `feature/02-barra-habilidades` | ✅ Iconos para las habilidades de los cinco Portadores |
| 03 | Menú de pausa: reordenar la barra, ajustes (con el idioma) y guardar y salir | `feature/03-pausa` | ⬜ |
| 04 | Botín al azar por semilla, rarezas, pérdida al morir y Códice | `feature/04-botin-y-codice` | ⬜ |
| 05 | Segunda solución para cada enemigo del Bosque y pista al azar | `feature/05-dos-soluciones` | ✅ Hecho dentro de la tarea 19 |
| 06 | Salas decoradas con interactuables (rompibles, entorno, altares, notas y secretos) | `feature/06-salas-vivas` | ⬜ |
| 07 | Casetas en las que se entra, con su interior | `feature/07-casetas` | ⬜ |
| 08 | PNJ con duelos 1 contra 1 y objetos exclusivos | `feature/08-duelos-pnj` | ⬜ |
| 09 | Salas de evento y secretas, y estructura de mapa más variada | `feature/09-eventos-y-secretos` | ⬜ |
| 10 | Sonido y música | `feature/10-audio` | 🟡 Efectos de sonido y ambiente hechos (D-046); falta la música |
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
