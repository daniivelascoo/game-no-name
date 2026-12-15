using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Tests;

/// <summary>Objetivo de prueba con vida, guardia y resistencias configurables.</summary>
internal sealed class TestTarget(int health = 1000, int guard = 50, Resistances? resistances = null, StatusSet? statuses = null)
    : ICombatTarget
{
    public string Name => "Objetivo";
    public int Health { get; private set; } = health;
    public bool IsDefeated => Health <= 0;
    public GuardMeter Guard { get; } = new(guard);
    public StatusSet Statuses { get; private set; } = statuses ?? StatusSet.Empty;
    public Resistances Resistances { get; } = resistances ?? Resistances.None;

    public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);
    public void SetStatuses(StatusSet statuses) => Statuses = statuses;
}
