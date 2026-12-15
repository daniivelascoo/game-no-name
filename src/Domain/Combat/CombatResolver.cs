using LaUltimaLlama.Domain.Combat.Combos;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Domain.Worlds;

namespace LaUltimaLlama.Domain.Combat;

/// <summary>Lo que ocurrió al aplicar un golpe. La presentación lo usa para animar y la aplicación para contar.</summary>
public sealed record HitOutcome(
    int DamageDealt,
    bool Nullified,
    bool GuardBroken,
    ComboKind? Combo,
    bool Defeated,
    IReadOnlyList<IDomainEvent> Events);

/// <summary>
/// Aplica un golpe a un objetivo: intangibilidad, combinaciones, resistencias, afinidad del mundo y guardia.
/// Solo orquesta; cada regla vive en su propia pieza (responsabilidad única).
/// </summary>
public sealed class CombatResolver(ComboResolver combos)
{
    public HitOutcome Apply(Hit hit, ICombatTarget target, WorldAffinity affinity)
    {
        var events = new List<IDomainEvent>();
        var statuses = target.Statuses;

        // Bajo un velo de sombra solo la Luz tiene efecto.
        if (statuses.Has(StatusEffect.ShadowVeil) && hit.Type != DamageType.Light)
            return new HitOutcome(0, Nullified: true, GuardBroken: false, Combo: null, Defeated: false, events);

        var combo = combos.Resolve(statuses, hit.Type);
        if (combo is not null)
        {
            statuses = combo.NewStatuses;
            events.Add(new ComboTriggered(target.Name, combo.Kind));
        }

        var resistance = target.Resistances.For(hit.Type);
        var guardBroken = combo?.BreaksGuard == true
            ? target.Guard.Break()
            : target.Guard.Absorb((int)Math.Round(hit.GuardDamage * resistance));
        if (guardBroken) events.Add(new GuardBroken(target.Name));

        var guardFactor = target.Guard.DamageFactor;
        if (statuses.Has(StatusEffect.Brittle) && combo?.Kind != ComboKind.Brittle)
        {
            guardFactor = 1.0;
            statuses = statuses.Without(StatusEffect.Brittle);
        }

        var multiplier = resistance * affinity.For(hit.Type) * (combo?.DamageMultiplier ?? 1.0) * guardFactor;
        var damage = (int)Math.Round(hit.Damage * multiplier);
        target.TakeDamage(damage);

        if (hit.AppliesStatus is { } applied && resistance > 0)
            statuses = statuses.With(applied);
        target.SetStatuses(statuses);

        return new HitOutcome(damage, Nullified: false, guardBroken, combo?.Kind, target.IsDefeated, events);
    }
}
