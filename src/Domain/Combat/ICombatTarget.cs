using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Combat;

// Interfaces pequeñas (segregación): un barril rompible solo necesita IDamageable.

public interface IDamageable
{
    string Name { get; }
    int Health { get; }
    bool IsDefeated { get; }
    void TakeDamage(int amount);
}

public interface IGuardable
{
    GuardMeter Guard { get; }
}

public interface IStatusReceiver
{
    StatusSet Statuses { get; }
    void SetStatuses(StatusSet statuses);
}

/// <summary>Un objetivo de combate completo: enemigos y jefes.</summary>
public interface ICombatTarget : IDamageable, IGuardable, IStatusReceiver
{
    Resistances Resistances { get; }
}
