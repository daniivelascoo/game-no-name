using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Combat.Combos;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Domain.Worlds;

namespace LaUltimaLlama.Domain.Tests;

public class CombatTests
{
    private readonly CombatResolver _combat = new(ComboResolver.Default());

    [Fact]
    public void Guard_reduces_damage_to_a_quarter_while_intact()
    {
        var target = new TestTarget(guard: 100);

        var outcome = _combat.Apply(new Hit(DamageType.Slash, 40, GuardDamage: 10), target, WorldAffinity.Neutral);

        Assert.Equal(10, outcome.DamageDealt);
        Assert.False(outcome.GuardBroken);
    }

    [Fact]
    public void Breaking_the_guard_lets_full_damage_through()
    {
        var target = new TestTarget(guard: 20);

        var outcome = _combat.Apply(new Hit(DamageType.Impact, 40, GuardDamage: 30), target, WorldAffinity.Neutral);

        Assert.True(outcome.GuardBroken);
        Assert.Equal(40, outcome.DamageDealt);
        Assert.Contains(outcome.Events, e => e is GuardBroken);
    }

    [Fact]
    public void Immune_target_takes_no_damage_and_no_guard_damage()
    {
        var beetle = new TestTarget(guard: 10, resistances: Resistances.Of((DamageType.Slash, 0)));

        var outcome = _combat.Apply(new Hit(DamageType.Slash, 50, GuardDamage: 50), beetle, WorldAffinity.Neutral);

        Assert.Equal(0, outcome.DamageDealt);
        Assert.False(beetle.Guard.IsBroken);
    }

    [Fact]
    public void Wet_plus_lightning_electrocutes_doubles_damage_and_stuns()
    {
        var target = new TestTarget(guard: 0, statuses: StatusSet.Of(StatusEffect.Wet));

        var outcome = _combat.Apply(new Hit(DamageType.Lightning, 20, 0), target, WorldAffinity.Neutral);

        Assert.Equal(ComboKind.Electrocuted, outcome.Combo);
        Assert.Equal(40, outcome.DamageDealt);
        Assert.True(target.Statuses.Has(StatusEffect.Stunned));
        Assert.False(target.Statuses.Has(StatusEffect.Wet));
    }

    [Fact]
    public void Wet_then_frost_then_impact_shatters_and_breaks_the_guard()
    {
        var target = new TestTarget(guard: 999, statuses: StatusSet.Of(StatusEffect.Wet));

        var freeze = _combat.Apply(new Hit(DamageType.Frost, 0, 0), target, WorldAffinity.Neutral);
        var shatter = _combat.Apply(new Hit(DamageType.Impact, 10, 0), target, WorldAffinity.Neutral);

        Assert.Equal(ComboKind.Frozen, freeze.Combo);
        Assert.Equal(ComboKind.Shattered, shatter.Combo);
        Assert.True(shatter.GuardBroken);
        Assert.Equal(30, shatter.DamageDealt);
    }

    [Fact]
    public void Poison_then_fire_explodes()
    {
        var target = new TestTarget(guard: 0, statuses: StatusSet.Of(StatusEffect.Poisoned));

        var outcome = _combat.Apply(new Hit(DamageType.Fire, 20, 0), target, WorldAffinity.Neutral);

        Assert.Equal(ComboKind.Explosion, outcome.Combo);
        Assert.Equal(50, outcome.DamageDealt);
    }

    [Fact]
    public void Brittle_makes_the_next_hit_ignore_the_guard_once()
    {
        var infernal = new TestTarget(guard: 999, statuses: StatusSet.Of(StatusEffect.Overheated));

        _combat.Apply(new Hit(DamageType.Frost, 0, 0), infernal, WorldAffinity.Neutral);
        var first = _combat.Apply(new Hit(DamageType.Impact, 40, 0), infernal, WorldAffinity.Neutral);
        var second = _combat.Apply(new Hit(DamageType.Impact, 40, 0), infernal, WorldAffinity.Neutral);

        Assert.Equal(40, first.DamageDealt);
        Assert.Equal(10, second.DamageDealt);
    }

    [Fact]
    public void Shadow_veil_ignores_everything_except_light()
    {
        var spectre = new TestTarget(guard: 0, statuses: StatusSet.Of(StatusEffect.ShadowVeil));

        var slash = _combat.Apply(new Hit(DamageType.Slash, 30, 0), spectre, WorldAffinity.Neutral);
        var light = _combat.Apply(new Hit(DamageType.Light, 10, 0), spectre, WorldAffinity.Neutral);

        Assert.True(slash.Nullified);
        Assert.Equal(ComboKind.Exposed, light.Combo);
        Assert.True(spectre.Statuses.Has(StatusEffect.Exposed));
    }

    [Fact]
    public void World_affinity_multiplies_damage()
    {
        var target = new TestTarget(guard: 0);
        var forest = WorldAffinity.Of((DamageType.Fire, 1.5));

        var outcome = _combat.Apply(new Hit(DamageType.Fire, 20, 0), target, forest);

        Assert.Equal(30, outcome.DamageDealt);
    }

    [Fact]
    public void Hit_can_leave_a_status_for_a_later_combo()
    {
        var target = new TestTarget(guard: 0);

        _combat.Apply(new Hit(DamageType.Impact, 0, 0, AppliesStatus: StatusEffect.Wet), target, WorldAffinity.Neutral);

        Assert.True(target.Statuses.Has(StatusEffect.Wet));
    }

    [Fact]
    public void Data_driven_attack_scales_with_the_attacker()
    {
        var attack = new DataDrivenAttack(new AttackDefinition(
            new AttackId("volteo"), "Golpe de volteo", DamageType.Impact, 10, 30, 10, TimeSpan.FromSeconds(3)));

        var hit = attack.Resolve(new AttackContext(PowerMultiplier: 1.5));

        Assert.Equal(15, hit.Damage);
        Assert.Equal(DamageType.Impact, hit.Type);
    }
}
