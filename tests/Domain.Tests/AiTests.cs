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

    [Fact]
    public void Green_beetle_ignores_slash_but_impact_flips_it()
    {
        var beetle = Spawn("voltear_para_exponer", resistances: Resistances.Of((DamageType.Slash, 0)));
        var brain = new EscarabajoVerdeBrain(1);

        var slash = Hit(beetle, brain, DamageType.Slash);
        var impact = Hit(beetle, brain, DamageType.Impact);

        Assert.Equal(0, slash.Outcome.DamageDealt);
        Assert.True(beetle.IsStunned);
        Assert.True(beetle.Guard.IsBroken);
        Assert.Equal("volteado", brain.Think(beetle, At(new Vec2(0, 50))).Pose);
        Assert.True(impact.Outcome.DamageDealt > 0);
    }

    [Fact]
    public void Sour_mushroom_blocks_from_the_front_but_not_from_behind()
    {
        var front = Spawn("bloquea_de_frente", guard: 0);
        var frontBrain = new SetaAgriaBrain(1);
        frontBrain.Think(front, At(new Vec2(0, 80)));
        var back = Spawn("bloquea_de_frente", guard: 0);
        var backBrain = new SetaAgriaBrain(1);
        backBrain.Think(back, At(new Vec2(0, 80)));

        var blocked = Hit(front, frontBrain, DamageType.Slash, damage: 40, from: new Vec2(0, 30));
        var clean = Hit(back, backBrain, DamageType.Slash, damage: 40, from: new Vec2(0, -30));

        Assert.Equal(6, blocked.Outcome.DamageDealt);
        Assert.Equal(40, clean.Outcome.DamageDealt);
    }

    [Fact]
    public void Frontal_impact_flips_the_sour_mushroom()
    {
        var seta = Spawn("bloquea_de_frente");
        var brain = new SetaAgriaBrain(1);
        brain.Think(seta, At(new Vec2(0, 80)));

        Hit(seta, brain, DamageType.Impact, from: new Vec2(0, 30));

        Assert.True(seta.IsStunned);
        Assert.True(seta.Statuses.Has(StatusEffect.Exposed));
    }

    [Fact]
    public void Horned_beetle_telegraphs_charges_and_stuns_itself_on_a_wall()
    {
        var beetle = Spawn("embiste");
        var brain = new CornudoBrain(1);
        var player = new Vec2(100, 0);

        Assert.Equal("aviso", brain.Think(beetle, At(player)).Pose);
        for (var i = 0; i < 8; i++) brain.Think(beetle, At(player));
        var charge = brain.Think(beetle, At(player));
        var crash = brain.Think(beetle, At(player, hitWall: true));

        Assert.Equal("embestir", charge.Pose);
        Assert.True(charge.Velocity.Length > 150);
        Assert.Equal("aturdido", crash.Pose);
        Assert.True(beetle.Guard.IsBroken);
    }

    [Fact]
    public void Runic_beetle_reflects_its_element_and_pierce_breaks_the_rune()
    {
        var beetle = Spawn("runa_refleja", guard: 100);
        var brain = new RunicoBrain(1);
        var element = brain.RuneElement;

        var reflected = Hit(beetle, brain, element);
        var pierce = Hit(beetle, brain, DamageType.Pierce);
        var afterBreak = Hit(beetle, brain, element);

        Assert.True(reflected.Reflected);
        Assert.Equal(0, reflected.Outcome.DamageDealt);
        Assert.False(brain.RuneIntact);
        Assert.True(beetle.Guard.IsBroken);
        Assert.False(afterBreak.Reflected);
        Assert.True(afterBreak.Outcome.DamageDealt > 0);
        Assert.True(pierce.Outcome.DamageDealt >= 0);
    }

    [Fact]
    public void Runic_beetle_changes_element_every_six_seconds()
    {
        var beetle = Spawn("runa_refleja");
        var brain = new RunicoBrain(1);
        var first = brain.RuneElement;

        for (var i = 0; i < 61; i++) brain.Think(beetle, At(new Vec2(50, 0)));

        Assert.NotEqual(first, brain.RuneElement);
    }

    [Fact]
    public void Brotin_leaves_a_spore_cloud_when_it_dies()
    {
        var brotin = Spawn("explota_al_morir", health: 5, guard: 0);

        var result = Hit(brotin, new BrotinBrain(1), DamageType.Slash, damage: 50);

        Assert.True(result.Outcome.Defeated);
        Assert.IsType<SporeCloud>(Assert.Single(result.DeathActions));
        Assert.Contains(result.Outcome.Events, e => e is EnemyDefeated);
    }

    [Fact]
    public void Mold_king_heals_on_moss_and_light_exposes_it_off_moss()
    {
        var king = Spawn("regenera_en_moho", health: 1000, guard: 0);
        var brain = new ReyMohoBrain(1);
        king.TakeDamage(500);

        for (var i = 0; i < 10; i++) brain.Think(king, At(new Vec2(50, 0), onMoss: true));
        var healed = king.Health;
        var halved = Hit(king, brain, DamageType.Slash, damage: 40);
        brain.Think(king, At(new Vec2(50, 0), onMoss: false));
        Hit(king, brain, DamageType.Light, damage: 0);
        var full = Hit(king, brain, DamageType.Slash, damage: 40);

        Assert.True(healed > 500);
        Assert.Equal(20, halved.Outcome.DamageDealt);
        Assert.Equal(40, full.Outcome.DamageDealt);
    }

    [Fact]
    public void Mold_king_summons_brotines()
    {
        var king = Spawn("regenera_en_moho");
        var brain = new ReyMohoBrain(1);

        var actions = Enumerable.Range(0, 45).SelectMany(_ => brain.Think(king, At(new Vec2(50, 0))).Actions).ToList();

        Assert.Contains(actions, a => a is SpawnMinions);
    }

    [Fact]
    public void Guardian_changes_phase_and_runes_protect_it_in_phase_two()
    {
        var guardian = Spawn("guardian_musgoso", health: 900, guard: 0);
        var brain = new GuardianBrain(1);

        guardian.TakeDamage(400);
        var change = brain.Think(guardian, At(new Vec2(80, 0), runes: 4));
        var protectedHit = Hit(guardian, brain, DamageType.Pierce, damage: 100);
        brain.Think(guardian, At(new Vec2(80, 0), runes: 0));
        var openHit = Hit(guardian, brain, DamageType.Pierce, damage: 100);

        Assert.Equal(2, brain.Phase);
        Assert.Contains(change.Actions, a => a is BossPhaseChanged { Phase: 2 });
        Assert.Equal(10, protectedHit.Outcome.DamageDealt);
        Assert.Equal(100, openHit.Outcome.DamageDealt);
    }

    [Fact]
    public void Guardian_takes_extra_damage_and_rains_spores_in_phase_three()
    {
        var guardian = Spawn("guardian_musgoso", health: 900, guard: 0);
        var brain = new GuardianBrain(1);
        guardian.TakeDamage(700);

        var actions = Enumerable.Range(0, 30).SelectMany(_ => brain.Think(guardian, At(new Vec2(80, 0))).Actions).ToList();
        var hit = Hit(guardian, brain, DamageType.Slash, damage: 40);

        Assert.Equal(3, brain.Phase);
        Assert.Contains(actions, a => a is SporeCloud);
        Assert.Equal(60, hit.Outcome.DamageDealt);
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
        foreach (var id in new[] { "explota_al_morir", "bloquea_de_frente", "regenera_en_moho", "voltear_para_exponer", "embiste", "runa_refleja", "guardian_musgoso" })
            Assert.True(registry.Has(id), id);
    }
}
