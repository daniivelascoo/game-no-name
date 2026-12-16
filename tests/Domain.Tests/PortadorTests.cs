using LaUltimaLlama.Domain.Characters.Passives;
using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Enemies;
using LaUltimaLlama.Domain.Players;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Tests;

/// <summary>Recursos y pasivas de los cinco Portadores (GDD §3).</summary>
public class PortadorTests
{
    private static readonly DataDrivenAttack Ability = new(new AttackDefinition(
        new AttackId("x"), "X", DamageType.Impact, 10, 0, 30, TimeSpan.FromSeconds(1)));

    private static Enemy Dummy() =>
        new EnemyFamily(new EnemyFamilyId("x"), "X",
            [new EnemyForm("X", new LevelRange(1, 60), 100, 0, 0, 0, Resistances.None, "x", StatusSet.Empty)]).Spawn(1);

    // ---------------------------------------------------------------- recursos

    [Fact]
    public void Aegis_gains_aegis_from_taking_hits_absorbing_and_striking()
    {
        var meter = new AegisMeter();
        var start = meter.Value;

        meter.OnHitTaken();
        meter.OnProjectileAbsorbed();
        meter.OnDealtHit(false);

        Assert.Equal(start + AegisMeter.PerHitTaken + AegisMeter.PerProjectile + AegisMeter.PerHitDealt, meter.Value);
    }

    [Fact]
    public void Selene_mana_refills_over_time()
    {
        var meter = new CrystalManaMeter();
        meter.Spend(60);

        meter.Tick(2);

        Assert.Equal(64, meter.Value);
    }

    [Fact]
    public void Hollow_corruption_rises_with_abilities_and_decays()
    {
        var player = new Player(resource: new CorruptionMeter());

        Assert.True(player.Use(Ability));
        Assert.Equal(30, player.Resource.Value);
        player.Tick(1);
        Assert.Equal(22, player.Resource.Value);
    }

    [Fact]
    public void Overloaded_corruption_hits_harder_and_hurts_hollow()
    {
        var meter = new CorruptionMeter();
        var player = new Player(resource: meter);
        meter.Spend(100);

        Assert.True(meter.IsOverloaded);
        Assert.Equal(1.5f, meter.PowerMultiplier);
        for (var i = 0; i < 30; i++) player.Tick(0.1f);
        Assert.Equal(5, player.HalfHearts);
        Assert.False(meter.IsOverloaded);
    }

    [Fact]
    public void Wren_momentum_grows_while_moving_and_a_critical_fills_it()
    {
        var meter = new MomentumMeter();
        meter.Spend(50);

        meter.Tick(5);
        Assert.Equal(0, meter.Value);
        meter.OnMoved(100);
        Assert.Equal(12f, meter.Value, 0.001f);
        meter.OnDealtHit(critical: true);
        Assert.Equal(100, meter.Value);
    }

    [Fact]
    public void Ash_gains_embers_by_collecting_them()
    {
        var meter = new EmberMeter();
        var start = meter.Value;

        meter.OnEmberCollected();

        Assert.Equal(start + EmberMeter.PerEmber, meter.Value);
    }

    [Fact]
    public void Every_resource_is_registered()
    {
        var registry = ResourceRegistry.Default();
        foreach (var id in new[] { "egida", "mana_cristalino", "corrupcion", "impulso", "ascuas" })
            Assert.True(registry.Has(id), id);
    }

    // ---------------------------------------------------------------- pasivas

    [Fact]
    public void Star_shield_only_absorbs_while_raised_and_boosts_the_next_strike()
    {
        var shield = new StarShield();

        Assert.False(shield.TryAbsorb());
        shield.Raise(2);
        Assert.True(shield.TryAbsorb());
        Assert.True(shield.TryAbsorb());
        Assert.Equal(1.8f, shield.ConsumeBonus(), 0.001f);
        Assert.Equal(1f, shield.ConsumeBonus());
        shield.Tick(2.1f);
        Assert.False(shield.IsRaised);
    }

    [Fact]
    public void Star_shield_keeps_at_most_three_shards()
    {
        var shield = new StarShield();
        shield.Raise(5);

        for (var i = 0; i < 6; i++) shield.TryAbsorb();

        Assert.Equal(StarShield.MaxShards, shield.Shards);
    }

    [Fact]
    public void Void_marks_stack_and_detonate_for_extra_damage()
    {
        var enemy = Dummy();
        for (var i = 0; i < 7; i++) VoidMarks.Mark(enemy);

        var hit = VoidMarks.Detonate(enemy, new Hit(DamageType.Impact, 10, 0));

        Assert.Equal(10 + VoidMarks.Max * VoidMarks.DamagePerMark, hit.Damage);
        Assert.Equal(0, enemy.Marks);
    }

    [Fact]
    public void Stepping_on_a_crystal_freezes_the_enemy_and_uses_the_crystal()
    {
        var garden = new CrystalGarden();
        garden.Seed(new Vec2(50, 50));
        var enemy = Dummy();

        Assert.Null(garden.Trigger(enemy, new Vec2(0, 0), 6));
        Assert.NotNull(garden.Trigger(enemy, new Vec2(52, 50), 6));
        Assert.True(enemy.Statuses.Has(StatusEffect.Frozen));
        Assert.Empty(garden.Crystals);
    }

    [Fact]
    public void Crystal_garden_keeps_the_newest_crystals_and_bursts_them_all()
    {
        var garden = new CrystalGarden();
        for (var i = 0; i < 8; i++) garden.Seed(new Vec2(i, 0));

        var burst = garden.BurstAll();

        Assert.Equal(CrystalGarden.MaxCrystals, burst.Count);
        Assert.Equal(new Vec2(2, 0), burst[0]);
        Assert.Empty(garden.Crystals);
    }

    [Fact]
    public void Lantern_spirit_attacks_nearby_enemies_on_its_own_rhythm()
    {
        var spirit = new LanternSpirit();

        Assert.False(spirit.Tick(1f, 40));
        Assert.True(spirit.Tick(0.7f, 40));
        Assert.False(spirit.Tick(0.1f, 40));
        Assert.False(spirit.Tick(5f, 200));
    }

    [Fact]
    public void Lantern_spirit_heals_every_five_embers()
    {
        var spirit = new LanternSpirit();

        var heals = Enumerable.Range(0, 10).Sum(_ => spirit.CollectEmber());

        Assert.Equal(2, heals);
    }

    [Fact]
    public void A_critical_needs_a_stunned_or_exposed_enemy()
    {
        var enemy = Dummy();
        Assert.False(Critical.Is(enemy));

        enemy.AddStatus(StatusEffect.Exposed, 2);

        Assert.True(Critical.Is(enemy));
    }
}
