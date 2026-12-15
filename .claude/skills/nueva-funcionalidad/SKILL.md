---
name: nueva-funcionalidad
description: Ciclo completo para implementar una tarea de La Última Llama (funcionalidad, mecánica, pantalla o corrección), desde leer el diseño y crear la rama hasta abrir y fusionar la PR en develop. Úsala siempre que se vaya a programar algo en este repo.
---

# Nueva funcionalidad: de la idea a la PR

Sigue los pasos en orden. Si uno falla, no pases al siguiente.

## 1. Entender qué pide el diseño

1. Busca la tarea en `docs/diseno/estado.md` (en la hoja de ruta o en la deuda). Si no está, añádela con el siguiente id libre.
2. Lee las secciones del `docs/diseno/GDD.md` que la afectan y las decisiones relacionadas en `decisiones.md`.
3. Si la petición del autor **contradice** el GDD o el GDD **no la cubre**, para y usa la skill `diseno-del-juego`:
   primero se pregunta al autor, luego se actualiza el GDD y después se programa. Nunca decidas el diseño en silencio.
4. Si cambia la jugabilidad, lanza el agente `guardian-diseno` con tu plan antes de programar.

## 2. Rama

```bash
git switch develop && git pull --ff-only
git switch -c feature/<id>-<descripcion>     # o fix/<id>-<descripcion>
```

## 3. Programar de dentro hacia fuera

1. **Domain**: tipos y reglas en C# puro. Escribe primero la prueba (`tests/Domain.Tests`) que describe el comportamiento.
2. **Application**: el caso de uso en `UseCases/` y, si necesita algo externo, un puerto en `Ports/`. Pruebas en `tests/Application.Tests`.
3. **Infrastructure**: el adaptador del puerto o el contenido nuevo en `Content/`.
4. **Game**: nodos, interfaz y efectos en `src/Game/scripts/`. Si hay servicios nuevos, conéctalos en `src/Game/Composition/CompositionRoot.cs`.
5. Para el contenido, usa las skills `nuevo-enemigo`, `nueva-sala`, `nueva-habilidad`, `nuevo-portador` y `pixel-art`.

Reglas que no se negocian (las vigilan el hook `capas-limpias` y el agente `revisor-arquitectura`):
- Las dependencias solo apuntan hacia dentro. `using Godot` solo puede aparecer en `src/Game`.
- Todo lo que afecta a la partida sale de la semilla.
- Si cambias un record de `Application/Saves`, sube la versión y añade la migración con su prueba.
- Los textos del juego van en español, en minúsculas con mayúscula inicial, y tienen que caber en 384×216.

## 4. Comprobar

```bash
dotnet build LaUltimaLlama.sln
dotnet test
```

Después, la skill `verificar-en-godot`: capturas que muestren la funcionalidad. Míralas de verdad.

## 5. Documentar

- `docs/diseno/estado.md`: marca la tarea (✅ o 🟡) y quita la deuda que hayas resuelto.
- Si cambió el diseño: `GDD.md` y `decisiones.md` (skill `diseno-del-juego`).
- `README.md`, solo si cambian los requisitos, los controles o las opciones de desarrollo.

## 6. Revisar y entregar

1. Lanza en paralelo `revisor-arquitectura` (con el diff contra develop) y, si toca la jugabilidad, `guardian-diseno`.
   Corrige lo que señalen.
2. Haz los commits y la PR con la skill `flujo-git`. La PR usa la plantilla `.github/pull_request_template.md`.
3. Espera a que el CI esté en verde y fusiona en `develop`.
4. Responde al autor con el resultado: qué hay nuevo, cómo probarlo (`git pull`, Alt+B y F5 en Godot), las
   capturas y las decisiones que queden pendientes.
