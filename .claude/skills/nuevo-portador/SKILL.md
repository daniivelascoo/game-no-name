---
name: nuevo-portador
description: Implementar o modificar un Portador (personaje jugable) de La Última Llama con su recurso, pasiva, ataque básico, habilidades base, sprites animados en 4 direcciones y selección. Úsala para Tilo, Brena, Ix, Nox, Maela o cualquier Portador nuevo.
---

# Portador

La tabla de Portadores del GDD (§3) es la referencia: título, rol, recurso, pasiva, ataque básico y meta.
**Todos los Portadores están disponibles desde el principio** (D-016): `IsAvailable` es siempre `true`.

## Pasos

1. **Datos** en `PrototypeContent`: `CharacterClass` con id, nombre, título, `CharacterRole`, nombre del recurso,
   id de la pasiva y las **4 habilidades base**, más `PassiveText`, `Goal` y `Difficulty`.
2. **Recurso**: si no se comporta como la Luz de Tilo (por ejemplo, la Guardia de Brena sube al bloquear),
   modélalo en el dominio (`src/Domain/Players/`) como una estrategia de recurso, con pruebas.
3. **Pasiva** en el dominio, como una estrategia identificada por `PassiveId` y con un registro similar a
   `BrainRegistry`, con pruebas. Nada de `if (portador == "brena")` repartidos por el código.
4. **Ataque básico** (clic izquierdo): una habilidad sin coste, con la skill `nueva-habilidad`.
5. **Arte** con la skill `pixel-art`: `<id>.png` (retrato de selección) y `<id>_sheet.png` con el mismo formato que
   Tilo (3 filas, abajo, arriba y lado, × 5 columnas: quieto, respirar, paso A, quieto y paso B).
   `PlayerNode` elige la hoja según el Portador.
6. **Pruebas**: `ContentValidationTests` exige que cada Portador tenga 4 habilidades base existentes. Añade las
   de su recurso y su pasiva.
7. **Verifica** en Godot: selección, movimiento en las 4 direcciones, básico, habilidades, pasiva y muerte.
