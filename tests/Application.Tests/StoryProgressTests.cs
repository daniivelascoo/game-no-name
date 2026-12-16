using LaUltimaLlama.Application.UseCases;
using LaUltimaLlama.Domain.Dialogues;

namespace LaUltimaLlama.Application.Tests;

public class StoryProgressTests
{
    private static readonly Dialogue Intro = new("intro", "inicio_expedicion", [new("narrador", "A")], []);
    private static readonly Dialogue Lumen = new("lumen_nace", "jefe_vencido", [new("lumen", "B")], []);
    private static readonly Dialogue Branch = new("rama", null, [new("lumen", "C")], []);

    [Fact]
    public async Task Each_moment_plays_its_dialogue_only_once_and_it_is_remembered()
    {
        using var game = new TestGame();
        var story = new StoryProgress(game.Saves, [Intro, Lumen, Branch]);

        Assert.Equal("intro", (await story.NextForAsync("inicio_expedicion"))?.Id);
        await story.MarkSeenAsync(["intro"]);

        Assert.Null(await story.NextForAsync("inicio_expedicion"));
        Assert.Equal("lumen_nace", (await story.NextForAsync("jefe_vencido"))?.Id);
        Assert.Null(await new StoryProgress(game.Saves, [Intro]).NextForAsync("inicio_expedicion"));
    }

    [Fact]
    public async Task Dialogues_without_trigger_never_start_on_their_own()
    {
        using var game = new TestGame();
        var story = new StoryProgress(game.Saves, [Branch]);

        Assert.Null(await story.NextForAsync(""));
    }
}
