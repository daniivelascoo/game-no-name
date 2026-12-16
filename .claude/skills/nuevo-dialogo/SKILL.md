---
name: nuevo-dialogo
description: Escribir o cambiar un diálogo de La Última Llama (narrador, Lumen, el Portador o un PNJ), con respuestas y en los cuatro idiomas. Úsala para cualquier escena de la historia (GDD §13) o conversación con PNJ.
---

# Diálogo

1. **Historia primero.** La escena tiene que encajar con el acto en que ocurre (GDD §13). Si el GDD no la recoge,
   propónsela al autor antes de escribirla.
2. **Archivo** `src/Game/content/dialogues/<id>.dlg`:
   ```
   id: lumen_nace
   trigger: jefe_vencido        (opcional: el momento en que se dispara solo; sin trigger solo se llega por una respuesta)
   ---
   narrador: DLG_LUMEN_1        (narrador, lumen, portador o el id de un PNJ)
   lumen: DLG_LUMEN_2
   > DLG_LUMEN_SI -> lumen_acepta   (respuesta que lleva a otro diálogo; sin «->», termina)
   ```
   Momentos que existen: `inicio_expedicion`, `jefe_vencido`. Uno nuevo se dispara desde `GameRoot.PlayStoryAsync`.
3. **Textos**: cada clave en los **cuatro** `src/Game/i18n/<idioma>.po`. Un PNJ necesita también `SPEAKER_<ID>`.
   Frases cortas: caben unas 40 letras por línea y 4 líneas.
4. **Cada diálogo con trigger se ve una sola vez** y se guarda en la Orden (`SeenDialogues`).
5. **Pruebas**: `TranslationTests` comprueba que todas las claves y ramas existen.
6. **Verifica** en Godot con `--dialogo=<id>` (abre ese diálogo a los 3 s) y capturas en dos idiomas.
