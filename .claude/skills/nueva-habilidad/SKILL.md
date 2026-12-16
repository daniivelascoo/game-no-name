---
name: nueva-habilidad
description: Añadir una habilidad, un ataque básico, un definitivo o una combinación de daño a La Última Llama (datos, forma visual, icono de la barra y pruebas). Úsala para crear o equilibrar habilidades de los Portadores.
---

# Nueva habilidad

## Diseño (GDD §3, §5 y §9)

- Cada habilidad pertenece a un Portador o es universal. Escribe su papel en las estrategias: qué enemigos
  resuelve y con qué se combina. Ayuda a cumplir el pilar «ninguna partida se gana igual».
- Las habilidades base de cada Portador están en su `StartingAttacks`; el resto se encuentra como botín.

## Pasos

1. **Datos**: un `AttackDefinition` en `PrototypeContent` con `Id` en snake_case, nombre, `DamageType`, poder,
   daño a la guardia, coste del recurso, recarga y estado aplicado. Si no se puede describir con datos, crea una
   clase que implemente `IAttack` en `src/Domain/Combat/`.
2. **Forma visual**: añade su entrada a `AttackVisuals` (`Arc`, `Cone`, `Projectile` o `Nova`; alcance, ángulo y
   nombre corto). Sale hacia la mira (`PlayerNode.Facing`).
3. **Icono** de la barra de herramientas con la skill `arte-3d`, en `src/Game/art/icons/<id>.png`.
4. **Combinación nueva**: una clase que implemente `IComboRule`, registrada en `ComboResolver.Default()`, con su prueba.
5. **Pruebas** en `tests/Domain.Tests/CombatTests.cs`: daño, resistencias y combos. Si cambian las reglas de la
   Mesa, también en `MesaDeAtaquesTests`.
6. **Equilibrio**: comprueba en Godot con `--goto=sala:<id> --god` que se siente bien (alcance, recarga y aviso visual).

## Textos

Todo nombre o texto visible es una clave (`ENEMY_…`, `ATTACK_…`, `ROOM_…`, `RESOURCE_…`, `PASSIVE_…`, `HINT_…`)
que se añade a los **cuatro** archivos `src/Game/i18n/<idioma>.po` (es, en, pt, fr). `TranslationTests` lo comprueba.
