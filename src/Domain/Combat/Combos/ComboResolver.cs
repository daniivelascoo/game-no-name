using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Combat.Combos;

/// <summary>Recorre las reglas en orden y aplica la primera que encaje (cadena de responsabilidad).</summary>
public sealed class ComboResolver(IEnumerable<IComboRule> rules)
{
    private readonly IReadOnlyList<IComboRule> _rules = rules.ToList();

    /// <summary>Las combinaciones del diseño, en orden de prioridad.</summary>
    public static ComboResolver Default() => new(
    [
        new FrozenImpactRule(),
        new WetLightningRule(),
        new WetFrostRule(),
        new FlammableFireRule(),
        new OverheatedFrostRule(),
        new ShadowVeilLightRule(),
    ]);

    public ComboResult? Resolve(StatusSet current, DamageType incoming) =>
        _rules.FirstOrDefault(r => r.AppliesTo(current, incoming))?.Apply(current);
}
