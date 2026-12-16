using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Application.UseCases;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Infrastructure.Content;
using LaUltimaLlama.Infrastructure.Purchases;

namespace LaUltimaLlama.Application.Tests;

public class ExpeditionFlowTests
{
    private static StartExpedition Start(TestGame g) => new(g.Saves, g.Issuer, g.Content, g.Clock, g.Seeds);
    private static ResolveDeath Death(TestGame g) => new(g.Saves, g.Store, g.Events, g.Clock);
    private static PurchaseExpedition Buy(TestGame g) => new(g.Store, g.Issuer, g.Saves);

    [Fact]
    public async Task First_expedition_is_free()
    {
        using var game = new TestGame();

        var result = await Start(game).ExecuteAsync(PrototypeContent.Aegis, PrototypeContent.Forest);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Value!.Expedition.Number);
    }

    [Fact]
    public async Task Dying_shows_the_summary_and_the_local_price()
    {
        using var game = new TestGame();
        var died = new List<PlayerDied>();
        game.Events.Subscribe<PlayerDied>(died.Add);
        var expedition = (await Start(game).ExecuteAsync(PrototypeContent.Aegis, PrototypeContent.Forest)).Value!.Expedition;
        expedition.EnterRoom("3-2");
        expedition.RecordEnemyDefeated();
        game.Clock.Now = game.Clock.Now.AddMinutes(24);

        var screen = await Death(game).ExecuteAsync(expedition, "Oso del abismo", 52);

        Assert.True(screen.IsSuccess);
        Assert.Equal("3-2", screen.Value!.Summary.Room);
        Assert.Equal(1, screen.Value.Summary.EnemiesDefeated);
        Assert.Equal(TimeSpan.FromMinutes(24), screen.Value.Summary.Duration);
        Assert.Equal("0,99 €", screen.Value.ExpeditionPrice.Display);
        Assert.False(screen.Value.HasUnusedTicket);
        Assert.Single(died);
        Assert.Null(await game.Saves.LoadExpeditionAsync());
    }

    [Fact]
    public async Task Second_expedition_needs_a_ticket()
    {
        using var game = new TestGame();
        var first = (await Start(game).ExecuteAsync(PrototypeContent.Aegis, PrototypeContent.Forest)).Value!.Expedition;
        await Death(game).ExecuteAsync(first, "Fatuo", 3);

        var second = await Start(game).ExecuteAsync(PrototypeContent.Aegis, PrototypeContent.Forest);

        Assert.False(second.IsSuccess);
    }

    [Fact]
    public async Task Paying_gives_one_ticket_that_is_consumed_on_start()
    {
        using var game = new TestGame();
        var first = (await Start(game).ExecuteAsync(PrototypeContent.Aegis, PrototypeContent.Forest)).Value!.Expedition;
        await Death(game).ExecuteAsync(first, "Fatuo", 3);

        var paid = await Buy(game).ExecuteAsync();
        var second = await Start(game).ExecuteAsync(PrototypeContent.Aegis, PrototypeContent.Forest);
        var third = await Start(game).ExecuteAsync(PrototypeContent.Aegis, PrototypeContent.Forest);

        Assert.True(paid.IsSuccess);
        Assert.True(second.IsSuccess);
        Assert.Equal(2, second.Value!.Expedition.Number);
        Assert.False(third.IsSuccess);
    }

    [Fact]
    public async Task Cancelled_purchase_gives_no_ticket()
    {
        using var game = new TestGame(new FakePurchaseService(PurchaseStatus.Cancelled));

        var result = await Buy(game).ExecuteAsync();
        var order = await game.Saves.LoadOrderAsync();

        Assert.False(result.IsSuccess);
        Assert.Empty(order.Tickets);
    }

    [Fact]
    public async Task Undelivered_purchases_are_recovered_once()
    {
        using var game = new TestGame();
        game.Store.AddUndelivered("recibo-1");
        game.Store.AddUndelivered("recibo-1");

        var delivered = await Buy(game).RecoverAsync();

        Assert.Equal(1, delivered);
        Assert.Single((await game.Saves.LoadOrderAsync()).Tickets);
    }

    [Fact]
    public async Task An_unfinished_expedition_is_resumed_with_its_seed_and_without_paying()
    {
        using var game = new TestGame();
        var started = await Start(game).ExecuteAsync(PrototypeContent.Aegis, PrototypeContent.Forest);

        var resumed = await new ResumeExpedition(game.Saves).ExecuteAsync();

        Assert.NotNull(resumed);
        Assert.Equal(started.Value!.Expedition.Number, resumed!.Expedition.Number);
        Assert.Equal(started.Value.Seed, resumed.Seed);
    }

    [Fact]
    public async Task Nothing_to_resume_after_dying()
    {
        using var game = new TestGame();
        var first = (await Start(game).ExecuteAsync(PrototypeContent.Aegis, PrototypeContent.Forest)).Value!.Expedition;
        await Death(game).ExecuteAsync(first, "Fatuo", 3);

        Assert.Null(await new ResumeExpedition(game.Saves).ExecuteAsync());
    }

    private static RerollSeed Reroll(TestGame g) => new(g.Saves, g.Seeds);

    private static async Task<StartedExpedition> DieAndPay(TestGame game, StartedExpedition run, bool newSeed)
    {
        await Death(game).ExecuteAsync(run.Expedition, "Fatuo", 3);
        Assert.True((await Buy(game).ExecuteAsync()).IsSuccess);
        if (newSeed) Assert.True((await Reroll(game).ExecuteAsync()).IsSuccess);
        return (await Start(game).ExecuteAsync(PrototypeContent.Aegis, PrototypeContent.Forest)).Value!;
    }

    [Fact]
    public async Task The_seed_is_kept_after_dying_unless_the_player_rerolls_it()
    {
        using var game = new TestGame();
        var first = (await Start(game).ExecuteAsync(PrototypeContent.Aegis, PrototypeContent.Forest)).Value!;

        var retry = await DieAndPay(game, first, newSeed: false);
        Assert.Equal(first.Seed, retry.Seed);

        var fresh = await DieAndPay(game, retry, newSeed: true);
        Assert.NotEqual(first.Seed, fresh.Seed);

        var retryFresh = await DieAndPay(game, fresh, newSeed: false);
        Assert.Equal(fresh.Seed, retryFresh.Seed);
    }

    [Fact]
    public async Task Rerolling_the_seed_requires_paying()
    {
        using var game = new TestGame();
        var first = (await Start(game).ExecuteAsync(PrototypeContent.Aegis, PrototypeContent.Forest)).Value!;
        await Death(game).ExecuteAsync(first.Expedition, "Fatuo", 3);

        var result = await Reroll(game).ExecuteAsync();

        Assert.False(result.IsSuccess);
        Assert.Equal(first.Seed, (await game.Saves.LoadOrderAsync()).Seed);
    }

    [Fact]
    public async Task Rerolling_the_seed_is_not_allowed_during_an_expedition()
    {
        using var game = new TestGame();
        await Start(game).ExecuteAsync(PrototypeContent.Aegis, PrototypeContent.Forest);

        Assert.False((await Reroll(game).ExecuteAsync()).IsSuccess);
    }

    [Fact]
    public async Task The_death_screen_shows_the_seed()
    {
        using var game = new TestGame();
        var first = (await Start(game).ExecuteAsync(PrototypeContent.Aegis, PrototypeContent.Forest)).Value!;

        var screen = await Death(game).ExecuteAsync(first.Expedition, "Fatuo", 3);

        Assert.Equal(first.Seed, screen.Value!.Seed);
    }

    [Fact]
    public async Task Every_portador_can_start_the_first_expedition()
    {
        foreach (var character in new[] { PrototypeContent.Aegis, PrototypeContent.Selene, PrototypeContent.Hollow, PrototypeContent.Wren, PrototypeContent.Ash })
        {
            using var game = new TestGame();

            var result = await Start(game).ExecuteAsync(character, PrototypeContent.Forest);

            Assert.True(result.IsSuccess, character.Value);
        }
    }

    [Fact]
    public async Task An_unknown_portador_cannot_start()
    {
        using var game = new TestGame();

        var result = await Start(game).ExecuteAsync(new("tilo"), PrototypeContent.Forest);

        Assert.False(result.IsSuccess);
        Assert.Equal(0, (await game.Saves.LoadOrderAsync()).ExpeditionsStarted);
    }

    [Fact]
    public async Task Launch_goes_to_character_select_first_then_to_the_death_menu_after_dying()
    {
        using var game = new TestGame();
        var launch = new GetLaunchState(game.Saves, new ResumeExpedition(game.Saves), game.Store);
        Assert.Equal(LaunchStep.ChooseCharacter, (await launch.ExecuteAsync()).Step);

        var first = (await Start(game).ExecuteAsync(PrototypeContent.Aegis, PrototypeContent.Forest)).Value!;
        Assert.Equal(LaunchStep.Resume, (await launch.ExecuteAsync()).Step);

        await Death(game).ExecuteAsync(first.Expedition, "Fatuo", 3);
        var afterDeath = await launch.ExecuteAsync();
        Assert.Equal(LaunchStep.Rekindle, afterDeath.Step);
        Assert.Equal(first.Seed, afterDeath.Seed);

        await Buy(game).ExecuteAsync();
        Assert.Equal(LaunchStep.ChooseCharacter, (await launch.ExecuteAsync()).Step);
    }
}
