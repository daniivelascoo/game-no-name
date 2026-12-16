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
        Assert.Contains($"\"Version\": {OrderSave.CurrentVersion}", await File.ReadAllTextAsync(Path.Combine(game.Folder, "orden.json")));
    }

    [Fact]
    public async Task Retired_portadores_become_the_new_ones()
    {
        using var game = new TestGame();
        Directory.CreateDirectory(game.Folder);
        await File.WriteAllTextAsync(Path.Combine(game.Folder, "orden.json"), """
            { "Version": 2, "ExpeditionsStarted": 1, "DiscoveredWeaknesses": [], "DefeatedBosses": [], "Tickets": [],
              "Seed": 7, "Characters": [
                { "CharacterId": "tilo", "LearnedAttacks": ["volteo"], "LearnedUltimates": [], "Relics": [], "EquippedAttacks": [] },
                { "CharacterId": "brena", "LearnedAttacks": [], "LearnedUltimates": [], "Relics": [], "EquippedAttacks": [] },
                { "CharacterId": "nox", "LearnedAttacks": [], "LearnedUltimates": [], "Relics": [], "EquippedAttacks": [] } ] }
            """);
        await game.Saves.SaveExpeditionAsync(new ExpeditionSave(1, 1, "maela", "bosque", "1-1",
            DateTimeOffset.UnixEpoch, 0, 0, 0, [], 0, 7));

        var order = await game.Saves.LoadOrderAsync();
        var expedition = await game.Saves.LoadExpeditionAsync();

        Assert.Equal(["aegis", "wren"], order.Characters.Select(c => c.CharacterId).ToArray());
        Assert.Equal(["volteo"], order.Characters[0].LearnedAttacks.ToArray());
        Assert.Equal("ash", expedition!.CharacterId);
        Assert.Equal(ExpeditionSave.CurrentVersion, expedition.Version);
    }

    [Fact]
    public async Task Version_3_gets_an_empty_list_of_seen_dialogues()
    {
        using var game = new TestGame();
        Directory.CreateDirectory(game.Folder);
        await File.WriteAllTextAsync(Path.Combine(game.Folder, "orden.json"), """
            { "Version": 3, "ExpeditionsStarted": 2, "Characters": [], "DiscoveredWeaknesses": [], "DefeatedBosses": [],
              "Tickets": [], "Seed": 5 }
            """);

        var order = await game.Saves.LoadOrderAsync();

        Assert.Equal(OrderSave.CurrentVersion, order.Version);
        Assert.Empty(order.SeenDialogues!);
        Assert.Equal(5, order.Seed);
    }
}
