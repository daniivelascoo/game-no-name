using LaUltimaLlama.Domain.Ai;
using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Combat.Combos;
using LaUltimaLlama.Domain.Enemies;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Domain.Worlds;

namespace LaUltimaLlama.Domain.Tests;

public class AiTests
{
    private readonly EnemyCombat _combat = new(new CombatResolver(ComboResolver.Default()));
    private static readonly Vec2 Origin = Vec2.Zero;

    private static Enemy Spawn(string behaviour, int health = 100, int guard = 40, Resistances? resistances = null) =>
        new EnemyFamily(new EnemyFamilyId("x"), "X",
            [new EnemyForm("X", new LevelRange(1, 60), health, 0, guard, 0, resistances ?? Resistances.None, behaviour, StatusSet.Empty)])
        .Spawn(10);

    private static Perception At(Vec2 player, float dt = 0.1f, bool onMoss = false, bool hitWall = false, int runes = 0) =>
        new(Origin, player, dt, onMoss, hitWall, 0, runes);

    private EnemyHitResult Hit(Enemy e, IEnemyBrain b, DamageType type, int damage = 20, int guard = 10, Vec2? from = null) =>
        _combat.Strike(new Hit(type, damage, guard), e, b, from ?? new Vec2(0, 30), Origin, WorldAffinity.Neutral);

    // ---------------------------------------------------------------- Escarabajo de obsidiana

    [Fact]
    public void Beetle_ignores_slash_but_impact_flips_it()
    {
        var beetle = Spawn("voltear_para_exponer", resistances: Resistances.Of((DamageType.Slash, 0)));
        var brain = new EscarabajoBrain(1);

        var slash = Hit(beetle, brain, DamageType.Slash);
        var impact = Hit(beetle, brain, DamageType.Impact);

        Assert.Equal(0, slash.Outcome.DamageDealt);
        Assert.True(beetle.IsStunned);
        Assert.True(beetle.Guard.IsBroken);
        Assert.Equal("volteado", brain.Think(beetle, At(new Vec2(0, 50))).Pose);
        Assert.True(impact.Outcome.DamageDealt > 0);
    }

    [Fact]
    public void Poison_corrodes_the_beetle_shell_without_flipping_it()
    {
        var beetle = Spawn("voltear_para_exponer", guard: 30, resistances: Resistances.Of((DamageType.Slash, 0)));
        var brain = new EscarabajoBrain(1);

        Hit(beetle, brain, DamageType.Poison, damage: 5);

        Assert.True(beetle.Guard.IsBroken);
        Assert.True(beetle.Statuses.Has(StatusEffect.Exposed));
        Assert.False(beetle.IsStunned);
    }

    // ---------------------------------------------------------------- Corteza hueca

    [Fact]
    public void Bark_blocks_from_the_front_but_not_from_behind()
    {
        var front = Spawn("bloquea_de_frente", guard: 0);
        var frontBrain = new CortezaBrain(1);
        frontBrain.Think(front, At(new Vec2(0, 80)));
        var back = Spawn("bloquea_de_frente", guard: 0);
        var backBrain = new CortezaBrain(1);
        backBrain.Think(back, At(new Vec2(0, 80)));

        var blocked = Hit(front, frontBrain, DamageType.Slash, damage: 40, from: new Vec2(0, 30));
        var clean = Hit(back, backBrain, DamageType.Slash, damage: 40, from: new Vec2(0, -30));

        Assert.Equal(6, blocked.Outcome.DamageDealt);
        Assert.Equal(40, clean.Outcome.DamageDealt);
    }

    [Fact]
    public void Fire_burns_the_bark_shield_for_good()
    {
        var bark = Spawn("bloquea_de_frente", guard: 0);
        var brain = new CortezaBrain(1);
        brain.Think(bark, At(new Vec2(0, 80)));

        Hit(bark, brain, DamageType.Fire, damage: 10, from: new Vec2(0, 30));
        var afterFire = Hit(bark, brain, DamageType.Slash, damage: 40, from: new Vec2(0, 30));

        Assert.True(brain.ShieldBurned);
        Assert.Equal(40, afterFire.Outcome.DamageDealt);
    }

    [Fact]
    public void Frontal_impact_flips_the_bark()
    {
        var bark = Spawn("bloquea_de_frente");
        var brain = new CortezaBrain(1);
        brain.Think(bark, At(new Vec2(0, 80)));

        Hit(bark, brain, DamageType.Impact, from: new Vec2(0, 30));

        Assert.True(bark.IsStunned);
        Assert.True(bark.Statuses.Has(StatusEffect.Exposed));
    }

    // ---------------------------------------------------------------- Jabalí espinoso

    private static (Enemy Boar, JabaliBrain Brain) ChargingBoar()
    {
        var boar = Spawn("embiste");
        var brain = new JabaliBrain(1);
        var player = new Vec2(100, 0);
        brain.Think(boar, At(player));
        for (var i = 0; i < 8; i++) brain.Think(boar, At(player));
        brain.Think(boar, At(player));
        return (boar, brain);
    }

    [Fact]
    public void Boar_telegraphs_charges_and_stuns_itself_on_a_tree()
    {
        var boar = Spawn("embiste");
        var brain = new JabaliBrain(1);
        var player = new Vec2(100, 0);

        Assert.Equal("aviso", brain.Think(boar, At(player)).Pose);
        for (var i = 0; i < 8; i++) brain.Think(boar, At(player));
        var charge = brain.Think(boar, At(player));
        var crash = brain.Think(boar, At(player, hitWall: true));

        Assert.Equal("embestir", charge.Pose);
        Assert.True(charge.Velocity.Length > 150);
        Assert.Equal("aturdido", crash.Pose);
        Assert.True(boar.Guard.IsBroken);
    }

    [Theory]
    [InlineData(DamageType.Frost)]
    [InlineData(DamageType.Impact)]
    public void Frost_or_impact_stops_a_charging_boar(DamageType type)
    {
        var (boar, brain) = ChargingBoar();
        Assert.Equal("Charge", brain.CurrentState);

        Hit(boar, brain, type, damage: 5);

        Assert.True(boar.IsStunned);
        Assert.Equal("Recover", brain.CurrentState);
    }

    [Fact]
    public void Slash_does_not_stop_a_charging_boar()
    {
        var (boar, brain) = ChargingBoar();

        Hit(boar, brain, DamageType.Slash, damage: 5);

        Assert.False(boar.IsStunned);
        Assert.Equal("Charge", brain.CurrentState);
    }

    // ---------------------------------------------------------------- Búho rúnico

    [Theory]
    [InlineData(DamageType.Fire)]
    [InlineData(DamageType.Frost)]
    [InlineData(DamageType.Lightning)]
    [InlineData(DamageType.Poison)]
    public void Owl_reflects_elemental_magic(DamageType type)
    {
        var owl = Spawn("runa_refleja", guard: 0);
        var result = Hit(owl, new BuhoBrain(1), type);

        Assert.True(result.Reflected);
        Assert.Equal(0, result.Outcome.DamageDealt);
    }

    [Theory]
    [InlineData(DamageType.Slash)]
    [InlineData(DamageType.Impact)]
    [InlineData(DamageType.Pierce)]
    public void Physical_blows_get_through_the_owl(DamageType type)
    {
        var owl = Spawn("runa_refleja", guard: 0);
        var result = Hit(owl, new BuhoBrain(1), type, damage: 30);

        Assert.False(result.Reflected);
        Assert.Equal(30, result.Outcome.DamageDealt);
    }

    [Fact]
    public void Light_dims_the_owl_runes_and_then_magic_gets_through()
    {
        var owl = Spawn("runa_refleja", guard: 100);
        var brain = new BuhoBrain(1);

        Hit(owl, brain, DamageType.Light, damage: 1);
        var fire = Hit(owl, brain, DamageType.Fire, damage: 20);

        Assert.False(brain.RunesLit);
        Assert.True(owl.Guard.IsBroken);
        Assert.False(fire.Reflected);
        Assert.True(fire.Outcome.DamageDealt > 0);
    }

    [Fact]
    public void Owl_runes_light_up_again_after_five_seconds()
    {
        var owl = Spawn("runa_refleja");
        var brain = new BuhoBrain(1);
        Hit(owl, brain, DamageType.Light, damage: 1);

        for (var i = 0; i < 51; i++) brain.Think(owl, At(new Vec2(200, 0)));

        Assert.True(brain.RunesLit);
    }

    // ---------------------------------------------------------------- Fatuo

    [Fact]
    public void Wisp_bursts_into_void_when_it_dies()
    {
        var wisp = Spawn("explota_al_morir", health: 5, guard: 0);

        var result = Hit(wisp, new FatuoBrain(1), DamageType.Slash, damage: 50);

        Assert.True(result.Outcome.Defeated);
        Assert.IsType<SporeCloud>(Assert.Single(result.DeathActions));
        Assert.Contains(result.Outcome.Events, e => e is EnemyDefeated);
    }

    [Fact]
    public void Frost_puts_the_wisp_out_without_a_burst()
    {
        var wisp = Spawn("explota_al_morir", health: 5, guard: 0);

        var result = Hit(wisp, new FatuoBrain(1), DamageType.Frost, damage: 50);

        Assert.True(result.Outcome.Defeated);
        Assert.Empty(result.DeathActions);
    }

    // ---------------------------------------------------------------- Oso de musgo

    [Fact]
    public void Bear_heals_and_halves_damage_on_moss_but_not_off_it()
    {
        var bear = Spawn("regenera_en_moho", health: 1000, guard: 0);
        var brain = new OsoBrain(1);
        bear.TakeDamage(500);

        for (var i = 0; i < 10; i++) brain.Think(bear, At(new Vec2(50, 0), onMoss: true));
        var healed = bear.Health;
        var halved = Hit(bear, brain, DamageType.Slash, damage: 40);
        brain.Think(bear, At(new Vec2(50, 0), onMoss: false));
        var full = Hit(bear, brain, DamageType.Slash, damage: 40);

        Assert.True(healed > 500);
        Assert.Equal(20, halved.Outcome.DamageDealt);
        Assert.Equal(40, full.Outcome.DamageDealt);
    }

    [Fact]
    public void Light_exposes_the_bear_off_moss()
    {
        var bear = Spawn("regenera_en_moho", health: 1000, guard: 0);
        var brain = new OsoBrain(1);
        brain.Think(bear, At(new Vec2(50, 0), onMoss: false));

        Hit(bear, brain, DamageType.Light, damage: 0);

        Assert.True(bear.Statuses.Has(StatusEffect.Exposed));
    }

    // ---------------------------------------------------------------- El Rey Ciervo

    [Fact]
    public void Stag_king_changes_phase_and_runes_protect_it_in_phase_two()
    {
        var king = Spawn("rey_ciervo", health: 900, guard: 0);
        var brain = new ReyCiervoBrain(1);

        king.TakeDamage(400);
        var change = brain.Think(king, At(new Vec2(80, 0), runes: 4));
        var protectedHit = Hit(king, brain, DamageType.Pierce, damage: 100);
        brain.Think(king, At(new Vec2(80, 0), runes: 0));
        var openHit = Hit(king, brain, DamageType.Pierce, damage: 100);

        Assert.Equal(2, brain.Phase);
        Assert.Contains(change.Actions, a => a is BossPhaseChanged { Phase: 2 });
        Assert.Equal(10, protectedHit.Outcome.DamageDealt);
        Assert.Equal(100, openHit.Outcome.DamageDealt);
    }

    [Fact]
    public void Stag_king_heart_opens_while_it_prepares_to_charge()
    {
        var king = Spawn("rey_ciervo", health: 900, guard: 0);
        var brain = new ReyCiervoBrain(1);
        king.TakeDamage(400);

        EnemyIntent intent;
        var guard = 0;
        do intent = brain.Think(king, At(new Vec2(80, 0), runes: 4));
        while (intent.Pose != "aviso" && ++guard < 200);
        var hit = Hit(king, brain, DamageType.Pierce, damage: 100);

        Assert.True(brain.HeartOpen);
        Assert.Equal(100, hit.Outcome.DamageDealt);
    }

    [Fact]
    public void Stag_king_takes_extra_damage_and_rains_void_in_phase_three()
    {
        var king = Spawn("rey_ciervo", health: 900, guard: 0);
        var brain = new ReyCiervoBrain(1);
        king.TakeDamage(700);

        var actions = Enumerable.Range(0, 30).SelectMany(_ => brain.Think(king, At(new Vec2(80, 0))).Actions).ToList();
        var hit = Hit(king, brain, DamageType.Slash, damage: 40);

        Assert.Equal(3, brain.Phase);
        Assert.Contains(actions, a => a is SporeCloud);
        Assert.Equal(60, hit.Outcome.DamageDealt);
    }

    [Fact]
    public void Stag_king_summons_wisps_in_phase_two()
    {
        var king = Spawn("rey_ciervo", health: 900, guard: 0);
        var brain = new ReyCiervoBrain(1);
        king.TakeDamage(400);

        var actions = Enumerable.Range(0, 60).SelectMany(_ => brain.Think(king, At(new Vec2(80, 0), runes: 4)).Actions).ToList();

        Assert.Contains(actions, a => a is SpawnMinions { Family.Value: "fatuos" });
    }

    [Fact]
    public void Statuses_expire_and_the_guard_comes_back()
    {
        var enemy = Spawn("voltear_para_exponer", guard: 30);
        enemy.AddStatus(StatusEffect.Stunned, 1);
        enemy.Guard.Break();

        for (var i = 0; i < 45; i++) enemy.Tick(0.1f);

        Assert.False(enemy.IsStunned);
        Assert.False(enemy.Guard.IsBroken);
    }

    [Fact]
    public void Poison_hurts_over_time()
    {
        var enemy = Spawn("explota_al_morir", health: 100);
        enemy.SetStatuses(StatusSet.Of(StatusEffect.Poisoned));

        for (var i = 0; i < 20; i++) enemy.Tick(0.1f);

        Assert.Equal(94, enemy.Health);
    }

    [Fact]
    public void Every_behaviour_is_registered()
    {
        var registry = BrainRegistry.Default();
        foreach (var id in new[] { "explota_al_morir", "bloquea_de_frente", "regenera_en_moho", "voltear_para_exponer", "embiste", "runa_refleja", "rey_ciervo" })
            Assert.True(registry.Has(id), id);
    }
}
