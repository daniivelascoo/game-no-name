---
name: flujo-git
description: Ramas, commits, pull requests, merge y versiones en La Última Llama (develop → feature/<id>-<descripcion> → PR → develop → main) con git y la API REST de GitHub. Úsala para crear una rama, hacer commits, abrir o fusionar una PR o publicar una versión en main.
---

# Flujo git del proyecto

Repositorio: `daniivelascoo/game-no-name`. La referencia completa está en `docs/flujo-de-trabajo.md`.
El hook `.claude/hooks/proteger-ramas.mjs` bloquea todo lo que se salga de este flujo.

## Rama

```bash
git switch develop && git pull --ff-only
git switch -c feature/<id>-<descripcion>
```
`<id>`: dos cifras, sacadas de `docs/diseno/estado.md`. `<descripcion>`: en minúsculas, sin tildes y con guiones.
Para errores, `fix/<id>-<descripcion>`.

## Commits

Conventional Commits en español, con ámbito cuando ayude:
`feat(portadores): …`, `fix(guardado): …`, `test(combate): …`, `docs(diseno): …`, `refactor: …`, `art: …`, `chore: …`.
Commits pequeños y que compilen. Nunca subas `.godot/`, `bin/`, `obj/` ni guardados.

## Pull request contra develop

La sesión puede no tener acceso a GraphQL: usa la API REST.

```bash
git push -u origin feature/<id>-<descripcion>
gh api repos/daniivelascoo/game-no-name/pulls \
  -f title='<tipo>: <resumen>' -f head='feature/<id>-<descripcion>' -f base='develop' \
  -F body=@/tmp/pr.md --jq '.number,.html_url'
```
El cuerpo sigue `.github/pull_request_template.md`.

## Comprobar el CI y fusionar

```bash
gh api repos/daniivelascoo/game-no-name/commits/<sha>/check-runs --jq '.check_runs[] | {name,status,conclusion}'
gh api -X PUT repos/daniivelascoo/game-no-name/pulls/<n>/merge -f merge_method=merge
git switch develop && git pull --ff-only
```
Solo se fusiona con el CI en verde y las revisiones de los agentes resueltas. No borres ramas remotas salvo que el autor lo pida.

## Versión (develop → main)

Cuando el autor lo pida, o cuando `develop` esté estable y probado en Godot:
```bash
gh api repos/daniivelascoo/game-no-name/pulls -f title='release: vX.Y.Z' -f head='develop' -f base='main' -F body=@/tmp/release.md
# con el CI en verde:
gh api -X PUT repos/daniivelascoo/game-no-name/pulls/<n>/merge -f merge_method=merge
gh api repos/daniivelascoo/game-no-name/git/refs -f ref='refs/tags/vX.Y.Z' -f sha='<sha del merge>'
```
Versionado semántico: MINOR para funcionalidades nuevas y PATCH para correcciones. Mientras sea un prototipo, 0.x.y.
