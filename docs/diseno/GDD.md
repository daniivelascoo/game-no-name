# La Última Llama · Documento de diseño

> **Fuente única de verdad del juego.** Si algo del código, de un documento antiguo o de una conversación
> contradice este archivo, manda este archivo. Para cambiar el diseño se edita aquí, se registra en
> [`decisiones.md`](decisiones.md) y se actualiza [`estado.md`](estado.md) en la misma PR.
> Este documento describe **cómo es el juego**, no qué está hecho: lo que falta va en `estado.md`.

Versión del documento: 5 · Última revisión: 16-12-2026

---

## 1. Visión

Roguelike de salas en HD-2D (escenarios 3D renderizados como pixel art y personajes en sprites 2D), con cámara cenital fija (como League of Legends o World of Warcraft con la cámara alejada). Es muy difícil, cada partida se resuelve
de una forma distinta y morir cuesta dinero: **0,99 € por cada nueva expedición** tras la primera.

### Pilares

1. **Ninguna partida se gana igual.** El botín, las rutas, los eventos y los Portadores cambian tanto que no
   sirve copiar la partida de otro. Ningún enemigo ni jefe tiene una única forma de vencerlo.
2. **Dificultad alta y justa.** Todo ataque enemigo se avisa antes de golpear. Si mueres, es porque podías leerlo.
3. **Mucho estímulo.** Salas llenas de cosas con las que interactuar, botín que brilla, combos con nombre, PNJ
   que te retan y casetas con sorpresas. Siempre hay algo que mirar, romper o abrir.
4. **Pixel art con profundidad.** Escenas 3D con luz, sombras y niebla reales, dibujadas como pixel art: nada de
   aspecto de plastilina. Cada mundo tiene una paleta y una iluminación propias que se reconocen al instante.
5. **Contenido ampliable.** La historia no depende de los mundos: se pueden añadir mundos, enemigos y jefes sin
   romperla. Todo el contenido se describe con datos.

---

## 2. Flujo de partida

1. **Primera partida (gratis).** Pantalla **Elige a tu Portador** con los **cinco Portadores disponibles desde
   el principio**. Al empezar se crea la **semilla** del mapa.
2. **Expedición.** Se recorren las salas del mundo: combate, botín, eventos, PNJ, casetas, Santuario y jefe.
3. **Muerte.** Termina la expedición y se pierde todo lo conseguido en ella (ver §9). El **menú de muerte**
   muestra el resumen, una pista y dos opciones, **las dos de pago**:
   - **Reintentar · misma semilla**: el mismo mapa desde cero.
   - **Reiniciar semilla**: un mapa nuevo. **Es el único sitio donde cambia la semilla.**
4. Tras pagar se vuelve a **elegir Portador** y se empieza desde cero.

Reglas:

- **Misma semilla = misma partida.** La semilla fija el mapa, las salas, los enemigos y sus niveles, el botín y
  los eventos. Nada depende del número de expedición.
- La semilla se guarda: si se cierra el juego en el menú de muerte o tras pagar, al volver sigue siendo la misma.
- Una expedición a medias se **continúa** al abrir el juego, sin pagar.
- Si el pago se hizo pero aún no se ha elegido Portador, al volver se va directamente a elegirlo (no se cobra dos veces).
- Perder un **duelo** contra un PNJ **no** es morir (ver §7).

---

## 3. Portadores

Los héroes jugables se llaman **Portadores**. Los cinco están disponibles desde la primera partida, y cada uno juega
de forma muy distinta: recurso, pasiva, ataque básico y su propio repertorio de habilidades. Sus nombres y títulos
están en inglés y son los mismos en todos los idiomas (§15).

| Portador | Rol | Aspecto | Recurso | Pasiva | Ataque básico (clic) |
| --- | --- | --- | --- | --- | --- |
| **Aegis**, *the Starbound* | Tanque | Armadura azul noche con vetas cian, yelmo con aletas, escudo con una galaxia y espada de luz | Égida | **Escudo estelar**: bloquear con el escudo absorbe proyectiles y los convierte en fragmentos que potencian su siguiente golpe | Tajo de luz (Corte) |
| **Selene**, *the Shardweaver* | Hechicera de control | Armadura ligera índigo, báculo con un gran cristal y cristales flotando a su alrededor | Maná cristalino | **Siembra de cristales**: sus habilidades dejan cristales que congelan o estallan | Esquirla (proyectil de Hielo) |
| **Hollow**, *the Veiled* | Mago oscuro de área | Capucha morada, ojos cian y báculo con una gema del Vacío | Corrupción (de alto riesgo: al máximo pega más y se daña a sí mismo) | **Marca del Vacío**: sus golpes marcan a los enemigos y sus habilidades detonan las marcas | Orbe del Vacío (proyectil lento que atraviesa) |
| **Wren**, *the Skyhunter* | Arquera móvil | Capa corta blanca y dorada, arco de luz y estela de cometa | Impulso | **Estela de cometa**: doble esquiva; cada golpe crítico recarga el impulso | Flecha de luz (Perforación) |
| **Ash**, *the Lanternkeeper* | Apoyo y control de zona | Túnica oscura con brasas y un farol de hierro forjado a mano | Ascuas | **Farol de campaña**: planta su farol al entrar en cada sala; el farol lanza brasas a lo que se acerque, y cada 5 ascuas recogidas cura | Brasa (proyectil de Fuego) |

- Las metas de cada Portador (por qué baja al Abismo) se definirán con la historia (§13).
- Cada Portador **empieza la expedición con 4 habilidades base propias**. El resto se consigue durante la partida (§9).

### Recursos

| Recurso | Cómo se gana | Cómo se gasta |
| --- | --- | --- |
| **Égida** (Aegis) | Al recibir golpes (+25), absorber proyectiles (+15), golpear (+4) y muy despacio con el tiempo | Las habilidades cuestan Égida |
| **Maná cristalino** (Selene) | Se recarga solo (12 por segundo) | Las habilidades cuestan maná |
| **Corrupción** (Hollow) | Las habilidades la **suben** en vez de gastarla; baja sola (8 por segundo) | Siempre puede lanzar. Al máximo hace un 50 % más de daño, pero pierde medio corazón cada 3 s hasta que baja |
| **Impulso** (Wren) | Al moverse; cada **crítico** (golpe a un enemigo aturdido, congelado o expuesto, que hace un 50 % más) lo llena | Las habilidades cuestan Impulso. Quieta no se recarga |
| **Ascuas** (Ash) | Recogiendo las ascuas que sueltan los enemigos dañados (+10); muy despacio con el tiempo | Las habilidades cuestan Ascuas. Cada 5 ascuas recogidas, el farol cura medio corazón |

### Habilidades base

| Portador | 1 | 2 | 3 | 4 |
| --- | --- | --- | --- | --- |
| **Aegis** | Golpe de escudo · Impacto, voltea | Embestida estelar · se lanza hacia delante y golpea (Impacto) | Juicio estelar · Luz en área, expone | Bastión · alza el escudo 2,5 s: absorbe proyectiles (Escudo estelar) |
| **Selene** | Prisión de cristal · Hielo en área, congela y siembra cristales | Lanza de cristal · Perforación que atraviesa y deja un cristal | Estallido · hace estallar todos sus cristales (Impacto) | Destello prismático · Luz en área |
| **Hollow** | Grieta · Impacto en cono, detona las marcas | Llama negra · Fuego en cono, quema el musgo | Cadenas del Vacío · Rayo que atraviesa | Colapso · atrae a los enemigos hacia él y detona las marcas |
| **Wren** | Flecha helada · Hielo | Lluvia de flechas · Perforación en cono amplio | Flecha ígnea · Fuego | Cometa · salta hacia delante y deja una estela de Luz |
| **Ash** | Farol ardiente · Fuego a su alrededor, quema el musgo | Humo venenoso · Veneno | Abrigo de brasas · el siguiente golpe no le hace daño y cura medio corazón | Luz del farol · Luz en área, expone y apaga runas, y vuelve a plantar el farol a su lado |

- Pasivas en números: cada fragmento del Escudo estelar suma un 40 % al siguiente golpe (hasta 3); Selene tiene como
  mucho 6 cristales en el suelo y el enemigo que pisa uno se congela 1,5 s; cada marca del Vacío (hasta 5) suma
  8 de daño al detonarse; el farol de Ash lanza una brasa cada 1,6 s a lo que tenga a menos de 90 px.
- **Lumen es el único compañero mágico** del juego (§13); lo de los Portadores es suyo y hecho a mano.
- Con este reparto, cada Portador tiene al menos una forma de vencer a cada criatura del Bosque (§6).
- El aspecto del Portador cambia con las mejoras que lleva (reliquias, rango de habilidades).

---

## 4. Controles

| Acción | Teclado y ratón | Mando |
| --- | --- | --- |
| Moverse | WASD / flechas | Stick izquierdo |
| Apuntar (el Portador mira y ataca hacia ahí) | Ratón | Stick derecho |
| Ataque básico | Clic izquierdo | RT |
| Habilidades de la barra | **1, 2, 3, 4** | X, A, B, Y |
| Esquivar | Espacio | RB |
| Interactuar | E | LB |
| Ir al Santuario | Mantener F 2 s en sala despejada | Mantener LT 2 s |
| Mapa | Mantener Tab | Select |
| **Pausa** | Esc | Start |

El clic derecho queda libre (reservado). En móvil habrá controles táctiles equivalentes.

---

## 5. Combate

- **Tipos de daño**: Corte, Impacto, Perforación, Fuego, Hielo, Rayo, Veneno y Luz.
- **Resistencias e inmunidades** por enemigo, **afinidad del mundo** (por ejemplo, en el Bosque el Fuego hace ×1,5
  y el Veneno ×0,5) y **barra de guardia** (mientras aguanta, el daño se reduce al 25 %).
- **Estados**: mojado, congelado, envenenado, aturdido, expuesto, en llamas…
- **Combos con nombre** al encadenar tipos y estados: Electrocutado, Congelado, Hecho añicos, Explosión, Quebradizo y Expuesto.
- **Aviso siempre**: antes de cada ataque fuerte, el enemigo se hincha, parpadea o muestra «!».
- **Regla de diseño: al menos dos soluciones.** Cada enemigo y cada jefe debe poder vencerse con, como mínimo,
  dos estrategias distintas (por ejemplo, el Escarabajo de obsidiana: voltearlo con Impacto, o corroer su caparazón con
  Veneno). La pista del menú de muerte muestra **una** de ellas, elegida al azar.

---

## 6. Mundos y salas

Cuatro mundos: **Bosque Umbrío**, **Ruinas Anegadas**, **Cripta Profunda** y **Fragua del Abismo**. Cada uno tiene:

- Sus propias familias de enemigos (no son recoloreados), con historia y tres formas por nivel.
- Su jefe, en una **arena especial**.
- Su **Santuario** (§8).
- Salas con forma libre (no todas rectangulares), al aire libre o interiores, con fondos acordes al ambiente.

### Tipos de sala

Inicio, combate, botín, **evento**, **PNJ**, **caseta**, **secreta**, Santuario y jefe. El generador las coloca
según la semilla, y la estructura del mapa varía entre partidas (más o menos ramas, salas secretas, atajos).

### Salas muy decoradas e interactuables

Cada sala está llena de detalles y **un buen número de ellos se puede usar**:

- **Rompibles**: arbustos, vasijas, barriles y setas. Pueden soltar monedas, corazones, luz o, raramente, una reliquia.
- **Del entorno**: setas que explotan, charcos que conducen el Rayo, musgo que arde, rocas que se empujan y
  palancas que abren pasos.
- **Altares y fuentes**: dan bendiciones temporales a cambio de algo (vida, monedas, una habilidad).
- **Notas y murales**: lore de la historia.
- **Secretos**: paredes agrietadas y suelo hueco que llevan a salas secretas.

### Bestiario del Bosque Umbrío

El Vacío corrompe el bosque: criaturas de verdes y marrones apagados con cristales violetas y ojos que brillan.
Tamaños según §14. Cada familia tiene tres formas (1–19, 20–39 y 40–60) en las que el cristal avanza y el color
se oscurece; cada forma cambia la silueta (más grande, más cristal, rasgos nuevos).

| Criatura (formas) | Tamaño | Qué hace | Solución 1 | Solución 2 |
| --- | --- | --- | --- | --- |
| **Fatuo** (Fatuo voraz, Fatuo del abismo) | Pequeño | Flota hacia ti y estalla en Vacío al morir | Matarlo de lejos | Rematarlo con Hielo: se apaga sin estallar |
| **Escarabajo de obsidiana** (de cristal, coronado) | Pequeño | Caparazón inmune al Corte | Voltearlo con Impacto | El Veneno corroe el caparazón y lo expone |
| **Corteza hueca** (nudosa, ancestral) | Mediano | Escudo de madera de frente; lanza astillas | Rodearla y golpear por detrás (o voltearla con Impacto) | El Fuego quema el escudo para siempre |
| **Jabalí espinoso** (de cuarzo, colmillo de vacío) | Mediano | Avisa y embiste | Esquivar para que choque contra un árbol | Frenarlo en plena carga con Hielo o Impacto (Raíces) |
| **Búho rúnico** (vigía, gran búho rúnico) | Mediano | Refleja la magia elemental y lanza runas | Golpes físicos: Corte, Impacto y Perforación | La Luz (Destello) apaga sus runas 5 s |
| **Oso de musgo** (cristalino, del abismo) | Grande | Sobre el musgo se cura y recibe la mitad | Quemar el musgo con Fuego | Sacarlo del musgo; allí la Luz lo expone |
| **El Rey Ciervo** (jefe, unos 50 px) | Jefe | 3 fases: embiste y hace brotar raíces; runas que lo protegen e invoca Fatuos; corazón al descubierto y lluvia de Vacío | Apagar las runas | Golpear su corazón de cristal cuando se prepara para embestir |

### Niveles de enemigos

- El nivel se ve sobre el enemigo («Nv 12») y va de 1 a 60.
- Sube con la profundidad de la sala dentro del mapa y con el mundo; **no** cambia con el número de expedición.
- Cada 20 niveles el enemigo cambia de forma: 1–19, 20–39 y 40–60, cada vez más temible.

---

## 7. PNJ y duelos

- Algunos PNJ retan al jugador a un **duelo 1 contra 1** en su propia arena.
- **Si ganas**, consigues un **objeto exclusivo** de ese PNJ, que no se puede obtener de otra forma.
- **Si pierdes, no mueres**: vuelves a la sala con la vida que tenías antes del duelo y sin el objeto.
  No se paga nada y la expedición sigue.
- Cada PNJ tiene su historia, su forma de luchar y un objeto exclusivo distinto.
- Cada duelo solo se puede jugar una vez por expedición.

---

## 8. Casetas y Santuario

### Casetas

Construcciones dentro de las salas en las que se puede **entrar** (pantalla interior). Dentro puede haber
objetos, vidas, monedas, habilidades, un comerciante, un PNJ o una trampa. Su contenido depende de la semilla.

### Santuario

- Cada mundo tiene uno. Se llega **en cualquier momento** desde una sala despejada (mantener F / LT) mediante
  una pantalla de carga; no hay acceso físico en el mapa.
- **Mesa de Ataques**: decides **qué llevas**: cuáles de las habilidades conseguidas van a los 4 huecos activos,
  el definitivo, las reliquias y las pociones. Avisa si falta algo importante para el mundo («Sin Impacto…»).
- Al salir vuelves a la sala desde la que entraste.

---

## 9. Progresión y botín

- **Dentro de una expedición** se consigue todo al azar, según la semilla: habilidades (cofres, casetas, eventos,
  jefes), reliquias, pociones, monedas y objetos exclusivos de duelo.
- **Al morir se pierde todo lo de la expedición** (D-022, propuesta pendiente de confirmar): se empieza desde cero con las 4 habilidades base del Portador.
- **Lo único que se conserva entre expediciones es el conocimiento**: el **Códice** guarda los enemigos vistos y las
  debilidades descubiertas.
- Rarezas del botín: común, rara, épica y legendaria, con color y brillo propios.
- **Sinergias**: las reliquias y habilidades se combinan con las pasivas de cada Portador (por ejemplo, con Selene
  las reliquias de Hielo hacen que sus cristales congelen más tiempo; con Hollow, las de daño en área amplían la detonación de sus marcas).

---

## 10. Interfaz

### En partida (HUD compacto)

- Arriba a la izquierda: corazones y la barra del recurso del Portador.
- Arriba a la derecha: minimapa.
- **Abajo, en el centro: barra de herramientas compacta** con el ataque básico y las **4 habilidades (1–4)**.
  Cada hueco muestra el **icono de la habilidad**, la tecla y la recarga en forma de barrido. El nombre solo
  aparece en un tooltip, para no ocupar pantalla.
- Mira en el suelo (anillo bajo el puntero) en lugar del cursor.

### Pausa (Esc / Start)

- **Reanudar.**
- **Barra de habilidades**: mover entre los huecos 1–4 las habilidades que llevas, arrastrando o con teclado y mando.
  Qué habilidades llevas se cambia en el Santuario.
- **Ajustes**: volumen de música y de efectos, pantalla completa y escala, sacudida de cámara (sí o no),
  números de daño (sí o no), parpadeos fuertes (sí o no, por accesibilidad), vibración del mando y ver controles.
- **Guardar y salir**: la expedición se conserva y se continúa al volver.

### Pantallas

Elige a tu Portador, menú de muerte (§2), victoria contra el jefe, Mesa de Ataques, casetas por dentro y Códice.

---

## 11. Estímulo y sensación de juego

- Números de daño, combos con nombre, «¡Guardia rota!», sacudida de cámara y parones de impacto breves.
- Botín que salta y brilla según su rareza, y cofres con animación de apertura.
- Muerte de los enemigos con estallido de partículas.
- Eventos sorpresa: un comerciante ambulante, un cofre trampa o una sala de desafío.
- Sonido y música propios de cada mundo.

---

## 12. Monetización

- La **primera expedición es gratis**. Cada **nueva expedición tras morir cuesta 0,99 €**, tanto con la misma
  semilla como reiniciándola.
- Perder un duelo no cuesta nada.
- Compra consumible por tienda (Steam, Google Play y App Store), validada en el servidor, que se convierte en un
  ticket de expedición.

---

## 13. Historia: la Llama y la Luz fría

El juego es una **analogía de la IA y la humanidad**, contada sin nombrarla nunca. **La Llama** es lo humano: lo
que se aprende practicando, equivocándose y volviendo a intentarlo. **La Luz fría** es lo que ilumina más que
nadie pero no arde. Su forma en el juego es **Lumen**, un compañero que empieza como chispa y acaba con tu cara.

La Llama que sostenía el mundo se apagó, y sus fragmentos cayeron al Abismo. Los **Portadores** bajan, cada uno
con su motivo (§3), para recuperarlos. La historia avanza por **actos ligados al progreso del jugador** (jefes
vencidos y dependencia de Lumen), no a un mundo concreto, así que añadir un mundo nuevo no exige cambiarla.
Se cuenta con diálogos (PNJ y Lumen), notas y murales.

### Los cuatro actos

1. **Antes.** El Portador está solo y aprende a base de morir. En los mundos asoman cristales violetas que nadie
   entiende: son la semilla de Lumen. Cada jefe tiene un corazón de ese cristal.
2. **El aliado.** Al romper el corazón del **primer jefe vencido**, sale Lumen: una chispa de luz fría que flota al
   lado del Portador y aprende mirándole. Ayuda en todo: ilumina, marca puntos débiles, lucha y hace avanzar más
   rápido. Los PNJ están encantados; los pueblos se llenan de su luz. Esta parte tiene que ser divertida.
3. **La dependencia.** Lumen empieza a hacer las cosas en lugar del Portador y, cada vez, aprende una de sus
   habilidades y se la quita (ver *Dependencia*). Los PNJ muestran lo mismo: un herrero que ya no recuerda cómo
   forjar, una cartógrafa que no sabe orientarse sin su luz. Lumen va tomando forma humana y sus frases se
   enfrían («Descansa. Yo me encargo»).
4. **El reemplazo.** Lumen tiene ya la forma del Portador: una copia de luz fría que dice que ya no hace falta.
   Es el **jefe final** y lucha con las habilidades que le quitó; el Portador solo cuenta con las que haya
   recuperado a mano.

### Los finales (el jugador elige)

Al vencer a la copia, se rompe y vuelve a ser la chispa del principio, asustada. **La reconciliación no es
obligatoria**:

- **Juntos**: el Portador la recoge. La Llama y la Luz se unen y Lumen vuelve como aliado con un **pacto**: ayuda,
  pero nunca ocupa una casilla de habilidad. Es la IA bien utilizada, y el juego sigue después del final.
- **Apagarla**: el Portador la extingue. El mundo vuelve a la oscuridad y a la Llama sola: un final distinto,
  más amargo, sin Lumen en lo que sigue.

### Diálogos

- Caja abajo, sin tapar la escena: retrato (el Portador, la chispa de Lumen o el PNJ), nombre y el texto letra a
  letra. E, clic o el botón de interactuar completan la frase o pasan a la siguiente; las respuestas se eligen
  con W/S o el ratón. El Portador no se mueve mientras se habla.
- Hablan el **narrador** (sin nombre), **Lumen**, el **Portador** elegido y los **PNJ**.
- Cada escena de la historia se dispara en un momento (empezar la primera expedición, vencer al primer jefe…),
  **se ve una sola vez** y se recuerda entre muertes.
- Escenas escritas: la introducción (acto 1) y el nacimiento de Lumen (acto 2), con una respuesta
  («Ven conmigo» o «No necesito ayuda») que por ahora solo cambia lo que dice Lumen.

### Lumen y la dependencia

- **Pedir ayuda**: desde el acto 2, Lumen ofrece ayuda con una tecla: termina una sala difícil, resuelve un
  acertijo o rescata un combate perdido. Siempre es tentador.
- **Dependencia**: cada ayuda aceptada sube una barra. En cada umbral, Lumen **se queda una casilla 1–4**: el icono
  pasa a ser el suyo y esa habilidad la lanza él cuando quiere, no cuando el jugador la necesita.
- Cuánto se pierde **depende sobre todo de cuánto se pide ayuda**; la historia solo obliga a una pérdida mínima.
  Se puede llegar al final apoyándose mucho en Lumen o casi nada, y el jefe final cambia según lo que haya quitado.
- **Recordar**: las habilidades perdidas se recuperan practicando, en salas de prueba sin ayuda y con PNJ que
  enseñan (los duelos de §7).
- **Su forma muestra la dependencia**: chispa, figura pequeña, silueta humana y, al final, la copia del Portador.
- Los **Fatuos** son ecos fallidos de Lumen. Los enemigos de los mundos siguientes serán cosas que Lumen va
  sustituyendo (autómatas, criaturas «optimizadas», ecos de luz).

---

## 14. Estilo visual: 3D realista de fantasía oscura

Sustituye al HD-2D (D-046, 30-12-2026). Referencias: las capturas de `tools/modelos3d/salida/` y `--galeria` en Godot.

- **Todo en 3D**: escenario y personajes son modelos 3D iluminados en tiempo real, con la cámara cenital fija de
  siempre (unos 57°, sigue al Portador y no se gira). Nada de pixel art ni de aspecto de plastilina: materiales
  realistas, mucho detalle de superficie y una noche oscura bien iluminada.
- **Proceso de arte** (en este orden, todo procedural y en el repositorio):
  1. **Construcción de mallas**: `tools/modelos3d` con Blender (bpy). Cuerpos con el modificador Skin a partir de un
     grafo de articulaciones, accesorios rígidos y piezas del escenario.
  2. **Mallas con esqueleto**: el mismo grafo da el esqueleto; pesos por distancia a los huesos; animaciones
     idle, walk, attack, cast, hurt y death por tipo de cuerpo (bípedo, cuadrúpedo, hexápodo, ave, fatuo).
  3. **Texturas PBR**: `tools/modelos3d/texturas.py` genera albedo, normal y rugosidad tileables por material
     (corteza, piedra, musgo, acero, oro, tela, cuero, pelaje, plumas, quitina, cristal, madera, hueso, agua).
  4. **Desgaste procedural**: un único sombreador (`weathered_pbr`) proyecta las texturas sin UVs y añade musgo en
     las caras que miran arriba, mugre cerca del suelo y humedad; el suelo mezcla musgo, caminos de tierra y musgo
     vivo sin casillas.
  5. **Luz direccional**: la luna, fría y rasante, con sombras en cascada.
  6. **Reflejos especulares**: metal y rugosidad PBR, reflejos en pantalla (SSR) y una sonda de reflejos por sala.
  7. **Reflejos planares**: el agua refleja la escena con una cámara reflejada, ondas y efecto Fresnel.
  8. **Bloom emisivo**: cristales del Vacío, runas, setas, ascuas, el farol y la magia brillan por encima del
     umbral HDR.
  9. **Luz volumétrica**: niebla que recoge la luz de la luna y del farol del Portador.
  10. **Gradación de color**: sombras verde azuladas, luces cálidas, curva S y algo menos de saturación (LUT 3D).
  11. **Efectos de sonido**: originales y sintetizados en `tools/audio/sonidos.py` (golpes, habilidades por tipo,
      pasos, cofres, runas, rugidos, menús y el ambiente del bosque en bucle).
- **Tamaños**: el Portador mide unos 1,8 casillas y se ve un 50 % mayor que su colisión para leerse desde la cámara
  alta; las criaturas pequeñas 0,6, las medianas 0,9 y las grandes 1,3 veces el Portador; los jefes, mucho más
  (El Rey Ciervo unas 3,5 casillas).
- **Paleta de los Portadores**: azul noche, índigo y violeta, con un acento propio (Aegis cian, Selene azul
  cristal, Hollow violeta, Wren dorado y Ash naranja). Los personajes llevan un contraluz suave para destacar.
- **Paleta por mundo**: el Bosque en verdes nocturnos con acentos dorados y cian; las Ruinas en azules y turquesas;
  la Cripta en morados con velas cálidas; la Fragua en negros y naranjas de lava.
- **Lectura del combate**: los avisos, los efectos y los números de daño se ven por encima del ambiente, y cada
  enemigo tiene su nivel y su barra de vida encima.
- **Interfaz**: en 2D por encima del 3D, diseñada a 480×270 y escalada a la pantalla. Corazones y barra de recurso
  arriba a la izquierda, minimapa arriba a la derecha y barra de habilidades abajo en el centro.
- **Plataformas**: el render completo (Forward+) es para ordenador; móvil usará el render ligero de Godot sin luz
  volumétrica (tarea 12).

---

## 15. Idiomas

- El juego sale desde el principio en **español, inglés, portugués y francés**.
- Ningún texto visible va escrito en el código: todos salen de archivos de traducción, uno por idioma.
- Los nombres y títulos de los Portadores son los mismos en todos los idiomas (Aegis, *the Starbound*…). Los
  nombres de los enemigos, objetos y lugares se traducen.
- La interfaz tiene que caber con el texto más largo de los cuatro idiomas (normalmente el francés o el portugués).
- Los textos están en `src/Game/i18n/<idioma>.po` (es, en, pt, fr), con las **mismas claves** en todos
  (`ENEMY_FATUO_1`, `ATTACK_GRIETA`, `ERROR_TOO_MANY`…). El contenido y los errores que ve el jugador guardan la
  clave, nunca la frase.
- Al empezar, el juego usa el **idioma del sistema** si es uno de los cuatro y, si no, el inglés. El selector de
  idioma estará en los ajustes del menú de pausa (tarea 03).
- En inglés, los Portadores son *Bearers*.
