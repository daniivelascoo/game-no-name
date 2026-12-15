using System.Collections.Immutable;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Worlds;

/// <summary>Multiplicadores de daño de un mundo. Bosque: Fuego ×1,5 y Veneno ×0,5.</summary>
public sealed record WorldAffinity
{
    public static readonly WorldAffinity Neutral = new(ImmutableDictionary<DamageType, double>.Empty);

    private readonly ImmutableDictionary<DamageType, double> _multipliers;

    private WorldAffinity(ImmutableDictionary<DamageType, double> multipliers) => _multipliers = multipliers;

    public static WorldAffinity Of(params (DamageType Type, double Multiplier)[] entries) =>
        new(entries.ToImmutableDictionary(e => e.Type, e => e.Multiplier));

    public double For(DamageType type) => _multipliers.TryGetValue(type, out var m) ? m : 1.0;
}
