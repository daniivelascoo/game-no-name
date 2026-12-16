# La Última Llama · instrucciones para Claude

Roguelike de salas en HD-2D (escenario 3D pixelado y personajes en sprites 2D) con cámara cenital fija, en Godot 4.8
(.NET) con C# sobre .NET 10. Disponible en español, inglés, portugués y francés. Muy difícil,
y cada nueva expedición tras morir cuesta 0,99 €. El autor habla español: **responde, documenta y escribe los
commits en español.** Los identificadores del código van en inglés. Los textos del juego salen de archivos de
traducción (ES, EN, PT, FR; GDD §15), nunca escritos en el código.

## Antes de tocar nada

1. **El diseño manda.** La única fuente de verdad es [`docs/diseno/GDD.md`](docs/diseno/GDD.md).
   Lee la sección que afecta a tu tarea. Si la tarea contradice el GDD o el GDD no dice nada, **pregunta al
   autor antes de programar**. Nunca inventes diseño en el código.
2. **Mira el estado** en [`docs/diseno/estado.md`](docs/diseno/estado.md) (qué hay hecho, la deuda y la hoja de ruta) y
   las decisiones en [`docs/diseno/decisiones.md`](docs/diseno/decisiones.md).
3. **Trabaja en una rama** `feature/<id>-<descripcion>` o `fix/<id>-<descripcion>` creada desde `develop`.
   Nunca hagas commit en `main` ni en `develop` (el hook lo impide). Detalle en [`docs/flujo-de-trabajo.md`](docs/flujo-de-trabajo.md).

## Reglas de arquitectura (resumen de [`docs/arquitectura.md`](docs/arquitectura.md))

- `Domain` no usa nada (ni Godot ni otros proyectos). `Application` solo usa `Domain`. `Infrastructure`
  implementa puertos de `Application`. `Game` (Godot) usa todo y es el único con `using Godot`.
- SOLID. Extiende añadiendo clases (estrategias, reglas o registros), no alargando `switch`.
- Contenido basado en datos. Lo que afecta a la partida sale de la semilla; nada de `Random.Shared` ni `GD.Rand*`
  para eso.
- Si cambias un record de `Application/Saves`, sube la versión y añade la migración con su prueba.
- Cada regla y cada caso de uso nuevos llegan con pruebas xUnit.
- Texto visible = **clave** en los cuatro `src/Game/i18n/<idioma>.po` (es, en, pt, fr) y `Loc.T("CLAVE")` en Godot.
  Los datos (nombres de enemigos, habilidades, salas) y los errores que ve el jugador también son claves.
  `TranslationTests` falla si falta una clave en algún idioma.

## Comandos

```bash
dotnet build LaUltimaLlama.sln          # compila todo, incluido el proyecto Godot
dotnet test                             # pruebas de dominio y aplicación
godot --path src/Game -- --autoplay     # jugar solo, para probar (ver opciones en docs/arquitectura.md)
```

## Skills del proyecto (`.claude/skills/`)

| Skill | Cuándo |
| --- | --- |
| `nueva-funcionalidad` | Cualquier tarea de la hoja de ruta: el ciclo completo, de la rama a la PR |
| `flujo-git` | Ramas, commits, PR, merge y versiones |
| `diseno-del-juego` | Consultar o cambiar el diseño sin dejar contradicciones |
| `nuevo-enemigo`, `nueva-sala`, `nueva-habilidad`, `nuevo-portador`, `nuevo-dialogo` | Añadir contenido |
| `verificar-en-godot` | Compilar, ejecutar y revisar capturas del juego |
| `arte-3d` | Arte HD-2D: escenarios 3D pixelados, sprites de personajes, imágenes de concepto e iconos |

## Agentes (`.claude/agents/`)

- `guardian-diseno`: comprueba que un plan o un cambio no contradiga el GDD. **Úsalo antes de cada PR que toque jugabilidad.**
- `revisor-arquitectura`: revisa el diff contra las reglas de capas, SOLID y pruebas. **Úsalo antes de cada PR con código.**
- `verificador-godot`: ejecuta el juego con capturas y dice si se ve y funciona como se espera.

## Estilo de la respuesta al autor

Resultados, no relato. Di qué se ha hecho, cómo probarlo (`git pull`, Alt+B y F5 en Godot) y qué decisión queda
pendiente, si la hay.
