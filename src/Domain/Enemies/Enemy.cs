using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Enemies;

/// <summary>Un enemigo en una sala. La etiqueta de nivel que se ve encima sale de <see cref="Level"/>.</summary>
public sealed class Enemy : ICombatTarget
{
    internal Enemy(EnemyFamilyId family, EnemyForm form, int level, int health, GuardMeter guard)
    {
        Family = family;
        Form = form;
        Level = level;
        Health = health;
        MaxHealth = health;
        Guard = guard;
        Statuses = form.InitialStatuses;
    }

    public EnemyFamilyId Family { get; }
    public EnemyForm Form { get; }
    public int Level { get; }
    public int MaxHealth { get; }
    public int Health { get; private set; }
    public GuardMeter Guard { get; }
    public StatusSet Statuses { get; private set; }

    public string Name => Form.Name;
    public Resistances Resistances => Form.Resistances;
    public bool IsDefeated => Health <= 0;

    public void TakeDamage(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        Health = Math.Max(0, Health - amount);
    }

    public void SetStatuses(StatusSet statuses) => Statuses = statuses;
}
