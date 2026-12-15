---
name: diseno-del-juego
description: Consultar o cambiar el diseño de La Última Llama sin dejar contradicciones. Úsala cuando una petición cambie o añada mecánicas, Portadores, controles, interfaz, progresión, monetización o contenido, o cuando el código y el GDD no coincidan.
---

# Diseño del juego: una sola verdad

- `docs/diseno/GDD.md`: **cómo es el juego**. Es la fuente única de verdad y no dice qué está hecho.
- `docs/diseno/decisiones.md`: registro numerado (D-xxx) de cada decisión con su estado. No se borra nada.
- `docs/diseno/estado.md`: qué está hecho, la deuda (código que contradice el GDD) y la hoja de ruta con los ids de rama.

## Consultar

Antes de programar, lee la sección del GDD que afecta a la tarea. Si el código hace otra cosa, manda el GDD.
Si no vas a corregirlo ahora, apúntalo en la «Deuda» de `estado.md`.

## Cambiar el diseño

1. **Detecta los choques.** Busca en el GDD y en `decisiones.md` todo lo relacionado (`grep -n` con palabras
   clave) y haz la lista de lo que contradice la petición del autor.
2. **Pregunta al autor** si hay ambigüedad o contradicción, con AskUserQuestion: opciones concretas y una de ellas
   marcada como recomendada. No decidas por él lo que cambia la experiencia de juego.
3. **Actualiza todo en la misma rama y PR:**
   - `GDD.md`: reescribe la sección para que quede coherente de principio a fin (no añadas parches del tipo
     «excepto…»). Sube la «Versión del documento» y actualiza la fecha.
   - `decisiones.md`: añade D-xxx con la fecha. Si sustituye a otra, marca la antigua como «Sustituida por D-xxx».
     Si la has decidido tú sin que el autor la confirme, márcala «Propuesta» y díselo.
   - `estado.md`: añade o ajusta las tareas y la deuda que genere el cambio.
4. Lanza el agente `guardian-diseno` para comprobar que el GDD no se contradice a sí mismo.

## Principios que no se rompen sin una decisión explícita del autor

Los pilares del §1 del GDD: ninguna partida se gana igual, dificultad alta y justa, mucho estímulo, retro
moderno y contenido ampliable. Además: misma semilla = misma partida, y los cinco Portadores están disponibles
desde el principio.
