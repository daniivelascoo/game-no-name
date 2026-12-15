using System.Collections.Immutable;

namespace LaUltimaLlama.Domain.Shared;

/// <summary>Conjunto inmutable de estados activos sobre un objetivo.</summary>
public sealed record StatusSet
{
    public static readonly StatusSet Empty = new(ImmutableHashSet<StatusEffect>.Empty);

    private readonly ImmutableHashSet<StatusEffect> _effects;

    private StatusSet(ImmutableHashSet<StatusEffect> effects) => _effects = effects;

    public static StatusSet Of(params StatusEffect[] effects) => new(effects.ToImmutableHashSet());

    public bool Has(StatusEffect effect) => _effects.Contains(effect);

    public StatusSet With(StatusEffect effect) => new(_effects.Add(effect));

    public StatusSet Without(StatusEffect effect) => new(_effects.Remove(effect));

    public IReadOnlyCollection<StatusEffect> All => _effects;

    public bool Equals(StatusSet? other) => other is not null && _effects.SetEquals(other._effects);

    public override int GetHashCode() => _effects.Aggregate(0, (hash, e) => hash ^ e.GetHashCode());
}
