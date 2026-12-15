using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Combat;

/// <summary>Contexto del atacante en el momento de golpear.</summary>
public sealed record AttackContext(double PowerMultiplier = 1.0);

/// <summary>
/// Un ataque equipable. Strategy: el resto del juego no sabe qué ataque concreto es,
/// solo que produce un <see cref="Hit"/>. Cualquier implementación sirve en cualquier hueco (Liskov).
/// </summary>
public interface IAttack
{
    AttackId Id { get; }
    string Name { get; }
    DamageType Type { get; }
    int Cost { get; }
    TimeSpan Cooldown { get; }
    Hit Resolve(AttackContext context);
}
