# Flujo de trabajo

```
main ◄── PR (release) ── develop ◄── PR ── feature/<id>-<descripcion>
                                   ◄── PR ── fix/<id>-<descripcion>
```

| Rama | Para qué | Se crea desde | Se integra en |
| --- | --- | --- | --- |
| `main` | Versiones publicables. Nadie hace commit directo. | — | — |
| `develop` | Integración. Nadie hace commit directo. | `main` | `main`, por PR de versión |
| `feature/<id>-<descripcion>` | Una tarea de `docs/diseno/estado.md` | `develop` | `develop`, por PR |
| `fix/<id>-<descripcion>` | Corrección de un error | `develop` | `develop`, por PR |

- `<id>` es el número de la tarea en `docs/diseno/estado.md` (dos cifras). Si la tarea no está, se añade primero.
- `<descripcion>` va en minúsculas, sin tildes y con guiones: `feature/02-barra-habilidades`.

## Ciclo de una tarea

1. `git switch develop && git pull --ff-only`
2. `git switch -c feature/<id>-<descripcion>`
3. Leer el GDD. Si la tarea cambia el diseño, actualizar `GDD.md`, `decisiones.md` y `estado.md` en la misma rama.
4. Programar de dentro hacia fuera: dominio con pruebas → casos de uso con pruebas → Godot.
5. `dotnet build` y `dotnet test` en verde; verificar en Godot con capturas.
6. Commits pequeños con [Conventional Commits](https://www.conventionalcommits.org/) en español:
   `feat(combate): ataque básico de Brena`, `fix(guardado): migración v1→v2`, `docs(diseno): …`,
   `test: …`, `refactor: …`, `chore: …`, `art: …`.
7. `git push -u origin feature/<id>-<descripcion>` y abrir la PR contra `develop` con la plantilla.
8. Revisión: CI en verde y los agentes `revisor-arquitectura` y `guardian-diseno` sin objeciones.
9. Merge (merge commit) en `develop`.

## Versión

Cuando `develop` está estable y probado en Godot: PR `develop → main` titulada `release: vX.Y.Z`, con el
resumen de los cambios. Tras el merge se crea la etiqueta `vX.Y.Z` en `main`.

## Protecciones

- El hook `.claude/hooks/proteger-ramas.mjs` impide hacer commit, merge o push directo a `main` y `develop`, los
  push forzados a esas ramas y crear ramas con un nombre fuera del formato.
- En GitHub, `main` y `develop` exigen PR y CI en verde.
