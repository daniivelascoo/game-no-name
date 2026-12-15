using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Application.UseCases;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Infrastructure.Content;
using LaUltimaLlama.Infrastructure.Purchases;

namespace LaUltimaLlama.Application.Tests;

public class ExpeditionFlowTests
{
    private static StartExpedition Start(TestGame g) => new(g.Saves, g.Issuer, g.Content, g.Clock);
    private static ResolveDeath Death(TestGame g) => new(g.Saves, g.Store, g.Events, g.Clock);
    private static PurchaseExpedition Buy(TestGame g) => new(g.Store, g.Issuer, g.Saves);

    [Fact]
    public async Task First_expedition_is_free()
    {
        using var game = new TestGame();

        var result = await Start(game).ExecuteAsync(PrototypeContent.Tilo, PrototypeContent.Forest);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Value!.Number);
    }

    [Fact]
    public async Task Dying_shows_the_summary_and_the_local_price()
    {
        using var game = new TestGame();
        var died = new List<PlayerDied>();
        game.Events.Subscribe<PlayerDied>(died.Add);
        var expedition = (await Start(game).ExecuteAsync(PrototypeContent.Tilo, PrototypeContent.Forest)).Value!;
        expedition.EnterRoom("3-2");
        expedition.RecordEnemyDefeated();
        game.Clock.Now = game.Clock.Now.AddMinutes(24);

        var screen = await Death(game).ExecuteAsync(expedition, "Rey Moho", 52);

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
        var first = (await Start(game).ExecuteAsync(PrototypeContent.Tilo, PrototypeContent.Forest)).Value!;
        await Death(game).ExecuteAsync(first, "Brotín", 3);

        var second = await Start(game).ExecuteAsync(PrototypeContent.Tilo, PrototypeContent.Forest);

        Assert.False(second.IsSuccess);
    }

    [Fact]
    public async Task Paying_gives_one_ticket_that_is_consumed_on_start()
    {
        using var game = new TestGame();
        var first = (await Start(game).ExecuteAsync(PrototypeContent.Tilo, PrototypeContent.Forest)).Value!;
        await Death(game).ExecuteAsync(first, "Brotín", 3);

        var paid = await Buy(game).ExecuteAsync();
        var second = await Start(game).ExecuteAsync(PrototypeContent.Tilo, PrototypeContent.Forest);
        var third = await Start(game).ExecuteAsync(PrototypeContent.Tilo, PrototypeContent.Forest);

        Assert.True(paid.IsSuccess);
        Assert.True(second.IsSuccess);
        Assert.Equal(2, second.Value!.Number);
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
        var started = await Start(game).ExecuteAsync(PrototypeContent.Tilo, PrototypeContent.Forest, seed: 1234);

        var resumed = await new ResumeExpedition(game.Saves).ExecuteAsync();

        Assert.NotNull(resumed);
        Assert.Equal(started.Value!.Number, resumed!.Expedition.Number);
        Assert.Equal(1234, resumed.Seed);
    }

    [Fact]
    public async Task Nothing_to_resume_after_dying()
    {
        using var game = new TestGame();
        var first = (await Start(game).ExecuteAsync(PrototypeContent.Tilo, PrototypeContent.Forest)).Value!;
        await Death(game).ExecuteAsync(first, "Brotín", 3);

        Assert.Null(await new ResumeExpedition(game.Saves).ExecuteAsync());
    }
}
