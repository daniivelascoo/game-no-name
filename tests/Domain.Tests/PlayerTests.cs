using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Players;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Tests;

public class PlayerTests
{
    private static readonly DataDrivenAttack Flame = new(new AttackDefinition(
        new AttackId("llamarada"), "Llamarada", DamageType.Fire, 18, 8, 20, TimeSpan.FromSeconds(6)));

    [Fact]
    public void A_hit_grants_brief_invulnerability()
    {
        var player = new Player();

        Assert.True(player.TakeHit(2));
        Assert.False(player.TakeHit(2));
        player.Tick(1f);
        Assert.True(player.TakeHit(1));
        Assert.Equal(3, player.HalfHearts);
    }

    [Fact]
    public void Abilities_cost_resource_and_have_cooldown()
    {
        var player = new Player(resource: new CrystalManaMeter());

        Assert.True(player.Use(Flame));
        Assert.Equal(80, player.Resource.Value);
        Assert.False(player.Use(Flame));
        player.Tick(6f);
        Assert.True(player.CanUse(Flame));
        Assert.Equal(100, player.Resource.Value);
    }

    [Fact]
    public void Not_enough_resource_blocks_the_ability()
    {
        var player = new Player(resource: new EmberMeter());
        player.Use(Flame);
        player.Use(new DataDrivenAttack(Flame.Definition with { Id = new AttackId("otra") }));

        Assert.False(player.CanUse(new DataDrivenAttack(Flame.Definition with { Id = new AttackId("tercera") })));
    }

    [Fact]
    public void A_ward_stops_the_next_hit()
    {
        var player = new Player();
        player.GrantWard();

        Assert.False(player.TakeHit(2));
        Assert.Equal(6, player.HalfHearts);
        Assert.False(player.HasWard);
    }

    [Fact]
    public void Wren_dodges_twice_in_a_row_and_charges_come_back()
    {
        var single = new Player();
        var wren = new Player(dashCharges: 2);

        Assert.True(single.TryDash());
        Assert.False(single.TryDash());
        Assert.True(wren.TryDash());
        Assert.True(wren.TryDash());
        Assert.False(wren.TryDash());
        wren.Tick(Player.DashCooldown + 0.01f);
        Assert.Equal(1, wren.DashCharges);
        wren.Tick(Player.DashCooldown + 0.01f);
        Assert.Equal(2, wren.DashCharges);
    }

    [Fact]
    public void Dying_needs_all_hearts_gone()
    {
        var player = new Player(maxHalfHearts: 2);

        player.TakeHit(5);

        Assert.True(player.IsDead);
    }
}
