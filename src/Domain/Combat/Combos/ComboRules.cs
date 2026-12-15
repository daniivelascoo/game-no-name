using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Combat.Combos;

/// <summary>Efecto de una combinación sobre el golpe que la dispara.</summary>
public sealed record ComboResult(ComboKind Kind, StatusSet NewStatuses, double DamageMultiplier, bool BreaksGuard);

/// <summary>
/// Una combinación «estado previo + tipo de daño». Abierto/cerrado: para añadir una combinación
/// se crea una regla nueva, sin tocar las existentes ni el resolutor.
/// </summary>
public interface IComboRule
{
    bool AppliesTo(StatusSet current, DamageType incoming);
    ComboResult Apply(StatusSet current);
}

/// <summary>Mojado + Rayo: daño doble y aturdimiento.</summary>
public sealed class WetLightningRule : IComboRule
{
    public bool AppliesTo(StatusSet current, DamageType incoming) =>
        current.Has(StatusEffect.Wet) && incoming == DamageType.Lightning;

    public ComboResult Apply(StatusSet current) => new(
        ComboKind.Electrocuted,
        current.Without(StatusEffect.Wet).With(StatusEffect.Electrocuted).With(StatusEffect.Stunned),
        DamageMultiplier: 2.0,
        BreaksGuard: false);
}

/// <summary>Mojado + Escarcha: congelado.</summary>
public sealed class WetFrostRule : IComboRule
{
    public bool AppliesTo(StatusSet current, DamageType incoming) =>
        current.Has(StatusEffect.Wet) && incoming == DamageType.Frost;

    public ComboResult Apply(StatusSet current) => new(
        ComboKind.Frozen,
        current.Without(StatusEffect.Wet).With(StatusEffect.Frozen),
        DamageMultiplier: 1.0,
        BreaksGuard: false);
}

/// <summary>Congelado + Impacto: hecho añicos. Daño triple y rompe la guardia.</summary>
public sealed class FrozenImpactRule : IComboRule
{
    public bool AppliesTo(StatusSet current, DamageType incoming) =>
        current.Has(StatusEffect.Frozen) && incoming == DamageType.Impact;

    public ComboResult Apply(StatusSet current) => new(
        ComboKind.Shattered,
        current.Without(StatusEffect.Frozen),
        DamageMultiplier: 3.0,
        BreaksGuard: true);
}

/// <summary>Aceite o veneno + Fuego: explosión.</summary>
public sealed class FlammableFireRule : IComboRule
{
    public bool AppliesTo(StatusSet current, DamageType incoming) =>
        incoming == DamageType.Fire && (current.Has(StatusEffect.Oiled) || current.Has(StatusEffect.Poisoned));

    public ComboResult Apply(StatusSet current) => new(
        ComboKind.Explosion,
        current.Without(StatusEffect.Oiled).Without(StatusEffect.Poisoned),
        DamageMultiplier: 2.5,
        BreaksGuard: false);
}

/// <summary>Sobrecalentado + Escarcha: quebradizo. El siguiente golpe ignora la guardia.</summary>
public sealed class OverheatedFrostRule : IComboRule
{
    public bool AppliesTo(StatusSet current, DamageType incoming) =>
        current.Has(StatusEffect.Overheated) && incoming == DamageType.Frost;

    public ComboResult Apply(StatusSet current) => new(
        ComboKind.Brittle,
        current.Without(StatusEffect.Overheated).With(StatusEffect.Brittle),
        DamageMultiplier: 1.0,
        BreaksGuard: false);
}

/// <summary>Velo de sombra + Luz: expuesto. Pierde la intangibilidad.</summary>
public sealed class ShadowVeilLightRule : IComboRule
{
    public bool AppliesTo(StatusSet current, DamageType incoming) =>
        current.Has(StatusEffect.ShadowVeil) && incoming == DamageType.Light;

    public ComboResult Apply(StatusSet current) => new(
        ComboKind.Exposed,
        current.Without(StatusEffect.ShadowVeil).With(StatusEffect.Exposed),
        DamageMultiplier: 1.0,
        BreaksGuard: false);
}
