using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Combat;

/// <summary>
/// Definición de datos de un ataque. Se carga desde los recursos del juego. <see cref="Effect"/> nombra un efecto
/// especial (embestida, bastión, estallido…) que el juego resuelve con su propio registro.
/// </summary>
public sealed record AttackDefinition(
    AttackId Id,
    string Name,
    DamageType Type,
    int Power,
    int GuardDamage,
    int Cost,
    TimeSpan Cooldown,
    StatusEffect? AppliesStatus = null,
    string? UnlockedBy = null,
    bool IsBasic = false,
    string? Effect = null);

/// <summary>Ataque que se comporta según sus datos. Cubre la mayoría de ataques sin escribir clases nuevas.</summary>
public sealed class DataDrivenAttack(AttackDefinition definition) : IAttack
{
    public AttackDefinition Definition { get; } = definition;
    public AttackId Id => Definition.Id;
    public string Name => Definition.Name;
    public DamageType Type => Definition.Type;
    public int Cost => Definition.Cost;
    public TimeSpan Cooldown => Definition.Cooldown;

    public Hit Resolve(AttackContext context) => new(
        Definition.Type,
        (int)Math.Round(Definition.Power * context.PowerMultiplier),
        Definition.GuardDamage,
        Definition.AppliesStatus);
}
