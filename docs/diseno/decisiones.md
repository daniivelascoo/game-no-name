# Registro de decisiones

Cada decisión de diseño o técnica que cambia el juego queda aquí, con fecha y estado. Una decisión **nunca se
borra**: si cambia, la antigua pasa a «Sustituida por D-xxx» y se añade la nueva. El GDD refleja siempre las
decisiones vigentes.

Estados: **Vigente** · **Sustituida** · **Propuesta** (pendiente de que la confirme el autor del juego).

| Id | Fecha | Decisión | Estado |
| --- | --- | --- | --- |
| D-001 | 2026-12 | Roguelike 2D de salas, muy difícil; cada expedición tras morir cuesta 0,99 €. | Vigente |
| D-002 | 2026-12 | Estilo «Opción A»: inspirado en la NES pero moderno (luz, partículas, interfaz limpia). Si algo parece demasiado antiguo, se corrige. | **Sustituida por D-025** |
| D-003 | 2026-12 | Cuatro mundos: Bosque Umbrío, Ruinas Anegadas, Cripta Profunda y Fragua del Abismo. | Vigente |
| D-004 | 2026-12 | Enemigos propios de cada mundo, con nivel visible de 1 a 60 y cambio de forma cada 20 niveles. | Vigente |
| D-005 | 2026-12 | Jefes con arena especial en cada mundo. | Vigente |
| D-006 | 2026-12 | Historia independiente de los mundos, para poder añadir mundos. | Vigente |
| D-007 | 2026-12 | Santuario por mundo, accesible en cualquier momento con pantalla de carga; Mesa de Ataques, pociones y reliquias. | Vigente (ver D-018) |
| D-008 | 2026-12 | Pantalla de muerte con pago (no tienda previa). | Vigente |
| D-009 | 2026-12 | Godot 4 con C#, arquitectura limpia (Domain, Application, Infrastructure, Game). PC (Steam), Android e iOS. | Vigente |
| D-010 | 2026-12 | .NET 10 LTS y Godot 4.8 (.NET 8 deja de tener soporte en noviembre de 2026). | Vigente |
| D-011 | 2026-12 | Salas de forma libre descritas en archivos `.room`; mapa generado por semilla. | Vigente |
| D-012 | 2026-12 | Apuntar con el ratón o el stick derecho; el Portador mira y ataca hacia la mira. | Vigente |
| D-013 | 2026-12 | Solo Tilo jugable; los demás Portadores bloqueados como «Próximamente». | **Sustituida por D-016** |
| D-014 | 2026-12 | La semilla se mantiene entre muertes; solo cambia con «Reiniciar semilla» en el menú de muerte, y ambas opciones son de pago. | Vigente |
| D-015 | 2026-12 | Misma semilla = misma partida: el número de expedición no cambia el mapa, los niveles ni el botín. | Vigente |
| D-016 | 2026-12-15 | Los cinco Portadores están disponibles desde la primera partida. | Vigente |
| D-017 | 2026-12-15 | Variedad como pilar: botín al azar, varias formas de vencer a cada enemigo y jefe, rutas y eventos distintos, y sinergias entre Portador y botín. | Vigente |
| D-018 | 2026-12-15 | Reparto entre pausa y Santuario: la pausa reordena las habilidades que llevas entre los huecos 1–4 e incluye los ajustes; el Santuario decide qué habilidades, reliquias y pociones llevas. | Vigente |
| D-019 | 2026-12-15 | Habilidades en las teclas 1–4, en una barra de herramientas con icono por habilidad; el clic izquierdo es el ataque básico de cada Portador. Sustituye a los ataques con clic izquierdo, clic derecho, Q y R. | Vigente |
| D-020 | 2026-12-15 | Duelos 1 contra 1 con PNJ por objetos exclusivos. Si pierdes vuelves a la sala con la vida que tenías y sin el objeto; no es una muerte. | Vigente |
| D-021 | 2026-12-15 | Salas muy decoradas con muchos objetos interactuables, casetas en las que se entra y salas de evento y secretas. | Vigente |
| D-022 | 2026-12-15 | Al morir se pierde todo lo de la expedición; solo se conserva el conocimiento (Códice). Cada Portador empieza con sus 4 habilidades base. Sustituye a «Conservas todo lo aprendido». | **Propuesta** |
| D-023 | 2026-12-15 | Cada enemigo y cada jefe tiene al menos dos formas de vencerlo; la pista de muerte muestra una al azar. | Vigente |
| D-024 | 2026-12-15 | Flujo de trabajo: develop → feature/<id>-<descripcion> → PR → develop → main. El diseño vive en `docs/diseno/`. | Vigente |
| D-025 | 2026-12-16 | El juego pasa a **3D con cámara cenital fija**, al estilo de LoL o de WoW con la cámara alejada. Sustituye al pixel art 2D. La ambientación nocturna del Bosque y la Cripta se mantiene. | Vigente |
| D-026 | 2026-12-16 | Portadores, PNJ y enemigos humanoides con **proporciones realistas**, al estilo de WoW (no cabezones). | **Sustituida por D-031** |
| D-027 | 2026-12-16 | Cámara algo más alejada que en la primera prueba 3D, para ver la sala casi entera. | **Sustituida por D-030** |
| D-028 | 2026-12-16 | Se mantiene el estilo de la interfaz de las imágenes de concepto: corazones, barra de recurso, minimapa y barra de habilidades. | Vigente |
| D-029 | 2026-12-16 | El 3D se **renderiza como pixel art** (baja resolución, caras planas, paleta limitada, contorno y tramado) porque el 3D suave parecía plastilina. | Sustituida por D-046 |
| D-030 | 2026-12-16 | Más detalle de pixel art: resolución interna de **480×270** y Portadores de **unos 32 px**. La distancia de la cámara se fija para cumplirlo. | Sustituida por D-046 |
| D-031 | 2026-12-16 | **HD-2D**: escenarios en 3D pixelado y personajes y enemigos como sprites 2D dibujados a mano, siguiendo las referencias del autor (caballero estelar, maga de cristal y mago encapuchado). | Sustituida por D-046 |
| D-032 | 2026-12-16 | Portadores de **unos 27 px** de alto. Enemigos a escala: pequeños 0,6, medianos 0,9 y grandes 1,3 veces el Portador; solo los jefes son claramente más grandes. | Sustituida por D-046 |
| D-033 | 2026-12-16 | **Portadores nuevos**, desde cero: Aegis (tanque), Selene (control), Hollow (mago del Vacío), Wren (arquera) y Ash (apoyo e invocador). Sustituyen a Tilo, Brena, Ix, Nox y Maela. Sigue vigente D-016: los cinco están disponibles desde el principio. | Vigente |
| D-034 | 2026-12-16 | Nombres de los Portadores en inglés, iguales en todos los idiomas. | Vigente |
| D-035 | 2026-12-16 | Juego en **español, inglés, portugués y francés** desde el principio, con todos los textos en archivos de traducción. | Vigente |
| D-036 | 2026-12-16 | Se descarta el bestiario oscuro del Bosque en 3D (Espora rastrera, Cadáver fúngico…). Los enemigos se rediseñarán como sprites HD-2D. | Vigente |
| D-037 | 2026-12-16 | **Bestiario del Bosque en HD-2D**: Fatuo, Escarabajo de obsidiana, Corteza hueca, Jabalí espinoso, Búho rúnico, Oso de musgo y el jefe El Rey Ciervo, con dos soluciones cada uno (GDD §6). Sustituye a Setas, Escarabajos y el Guardián Musgoso. | Vigente |
| D-038 | 2026-12-16 | El Rey Ciervo mide **unos 50 px**, casi el doble que un Portador. | Vigente |
| D-039 | 2026-12-16 | **Habilidades base de los cinco Portadores**, sus recursos y sus pasivas en números (GDD §3). Cada Portador empieza solo con sus 4 habilidades; las de Tilo quedan para el botín (tarea 04). | Vigente |
| D-040 | 2026-12-16 | **Historia: la Llama y la Luz fría**, analogía de la IA sin nombrarla. Compañero **Lumen** (nombre provisional); cuatro actos (antes, aliado, dependencia, reemplazo) ligados al progreso y no a los mundos, para que la historia siga siendo independiente de ellos (GDD §13). | Vigente |
| D-041 | 2026-12-16 | Lumen quita casillas de habilidad según **cuánto se le pide ayuda**, con una pérdida mínima por historia; se recuperan practicando. | Vigente |
| D-042 | 2026-12-16 | **Dos finales**: reconciliarse con Lumen (pacto: ayuda sin ocupar casillas) o apagarlo. La reconciliación no es obligatoria. | Vigente |
| D-043 | 2026-12-16 | El espíritu del farol de Ash pasa a ser un **farol de campaña** hecho a mano: Lumen es el único compañero mágico. | Vigente |
| D-044 | 2026-12-16 | Traducciones en **un archivo .po por idioma** con claves comunes; idioma por defecto el del sistema (o inglés); selector en los ajustes de la pausa. | Vigente |
| D-045 | 2026-12-16 | **Diálogos** en archivos `.dlg` con claves de traducción, respuestas que ramifican y un disparador por momento; cada escena se ve una vez y se guarda en la Orden (guardado v4). | Vigente |
| D-046 | 2026-12-30 | **3D realista** en lugar de HD-2D: mallas y esqueletos procedurales en Blender, texturas PBR, desgaste procedural, luna direccional, reflejos especulares y planares, bloom, luz volumétrica, gradación de color y sonidos originales (GDD §14). Sustituye a D-029 a D-032. | Vigente |
