---
name: nuevo-portador
description: Implementar o modificar un Portador (personaje jugable) de La Última Llama con su recurso, pasiva, ataque básico, habilidades base, sprites animados en 4 direcciones y selección. Úsala para Aegis, Selene, Hollow, Wren, Ash o cualquier Portador nuevo.
---

# Portador

La tabla de Portadores del GDD (§3) es la referencia: título, rol, recurso, pasiva, ataque básico y meta.
**Todos los Portadores están disponibles desde el principio** (D-016): no hay bloqueos.

## Pasos

1. **Datos** en `PrototypeContent`: `CharacterClass` con id, nombre, título, `CharacterRole`, nombre del recurso,
   id de la pasiva y las **4 habilidades base**, más `ResourceId`, `BasicAttack`, `DashCharges`, `PassiveText`,
   `Goal` y `Difficulty`. Las habilidades con algo especial llevan `effect:` en sus datos.
2. **Recurso**: una subclase de `ResourceMeter` (`src/Domain/Players/ResourceMeter.cs`) registrada en
   `ResourceRegistry`, con pruebas. Sus ganchos: `OnHitTaken`, `OnProjectileAbsorbed`, `OnDealtHit`, `OnMoved`,
   `OnEmberCollected`, `PowerMultiplier` y lo que devuelve `Tick` (daño a sí mismo).
3. **Pasiva**: las reglas en `src/Domain/Characters/Passives/` (con pruebas) y su conexión con la sala en
   `src/Game/scripts/Portadores/PortadorPassives.cs` (`IPortadorPassive`, registrada por `PassiveId`).
   Los efectos especiales de las habilidades van en `AbilityEffects.cs` (`IAbilityEffect`, por `effect`).
   Nada de `if (portador == "aegis")` repartidos por el código.
4. **Ataque básico** (clic izquierdo): una habilidad sin coste, con la skill `nueva-habilidad`.
5. **Arte** con la skill `arte-3d`: sprite HD-2D de unos 27 px (D-031, D-032) de frente en `tools/art/heroes.py`,
   y de lado y espalda en `tools/art/heroes_anim.py`, que genera la hoja de reposo y caminar en 4 direcciones.
   Iconos de sus habilidades en `tools/art/iconos.py` y su forma en `AttackVisuals`.
   El nombre y el título van en inglés y son iguales en todos los idiomas (D-034).
6. **Pruebas**: `ContentValidationTests` y `PortadoresContentTests` comprueban sus datos; añade las de su recurso y
   su pasiva en `PortadorTests`.
7. **Verifica** en Godot: selección, movimiento en las 4 direcciones, básico, habilidades, pasiva y muerte.

## Textos

Todo nombre o texto visible es una clave (`ENEMY_…`, `ATTACK_…`, `ROOM_…`, `RESOURCE_…`, `PASSIVE_…`, `HINT_…`)
que se añade a los **cuatro** archivos `src/Game/i18n/<idioma>.po` (es, en, pt, fr). `TranslationTests` lo comprueba.
