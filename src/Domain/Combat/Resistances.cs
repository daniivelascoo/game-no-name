using System.Collections.Immutable;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Combat;

/// <summary>Multiplicador de daño por tipo. 0 significa inmune; los tipos no indicados valen 1.</summary>
public sealed record Resistances
{
    public static readonly Resistances None = new(ImmutableDictionary<DamageType, double>.Empty);

    private readonly ImmutableDictionary<DamageType, double> _multipliers;

    private Resistances(ImmutableDictionary<DamageType, double> multipliers) => _multipliers = multipliers;

    public static Resistances Of(params (DamageType Type, double Multiplier)[] entries) =>
        new(entries.ToImmutableDictionary(e => e.Type, e => e.Multiplier));

    public double For(DamageType type) => _multipliers.TryGetValue(type, out var m) ? m : 1.0;

    public bool IsImmuneTo(DamageType type) => For(type) == 0;
}
