using LaUltimaLlama.Application.Saves;

namespace LaUltimaLlama.Application.Tests;

public class SaveMigrationTests
{
    private const string OrderV1 = """
        { "Version": 1, "ExpeditionsStarted": 3, "Characters": [], "DiscoveredWeaknesses": [],
          "DefeatedBosses": [], "Tickets": [] }
        """;

    [Fact]
    public async Task A_version_1_save_is_migrated_and_keeps_its_progress()
    {
        using var game = new TestGame();
        Directory.CreateDirectory(game.Folder);
        await File.WriteAllTextAsync(Path.Combine(game.Folder, "orden.json"), OrderV1);

        var order = await game.Saves.LoadOrderAsync();

        Assert.Equal(OrderSave.CurrentVersion, order.Version);
        Assert.Equal(3, order.ExpeditionsStarted);
        Assert.Equal(0, order.Seed);
    }

    [Fact]
    public async Task Migrating_takes_the_seed_of_the_expedition_in_progress()
    {
        using var game = new TestGame();
        await game.Saves.SaveExpeditionAsync(new ExpeditionSave(1, 3, "tilo", "bosque", "1-1",
            DateTimeOffset.UnixEpoch, 0, 0, 0, [], 0, 4321));
        await File.WriteAllTextAsync(Path.Combine(game.Folder, "orden.json"), OrderV1);

        var order = await game.Saves.LoadOrderAsync();

        Assert.Equal(4321, order.Seed);
        Assert.Contains("\"Version\": 2", await File.ReadAllTextAsync(Path.Combine(game.Folder, "orden.json")));
    }
}
