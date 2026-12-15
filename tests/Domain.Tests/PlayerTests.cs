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
    public void Attacks_cost_light_and_have_cooldown()
    {
        var player = new Player(maxLight: 30);

        Assert.True(player.Use(Flame));
        Assert.False(player.Use(Flame));
        player.Tick(6f);
        Assert.True(player.CanUse(Flame));
        Assert.Equal(30, player.Light);
    }

    [Fact]
    public void Not_enough_light_blocks_the_attack()
    {
        var player = new Player(maxLight: 10);

        Assert.False(player.Use(Flame));
    }

    [Fact]
    public void Dying_needs_all_hearts_gone()
    {
        var player = new Player(maxHalfHearts: 2);

        player.TakeHit(5);

        Assert.True(player.IsDead);
    }
}
