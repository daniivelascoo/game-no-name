using LaUltimaLlama.Domain.Dialogues;

namespace LaUltimaLlama.Domain.Tests;

public class DialogueTests
{
    private const string Start = """
        id: inicio
        trigger: jefe_vencido
        ---
        # comentario
        narrador: A
        lumen: B
        > SI -> rama
        > NO
        """;

    private const string Branch = """
        id: rama
        ---
        portador: C
        """;

    private static IReadOnlyDictionary<string, Dialogue> All() =>
        new[] { DialogueParser.Parse(Start), DialogueParser.Parse(Branch) }.ToDictionary(d => d.Id);

    [Fact]
    public void Parses_header_lines_and_choices()
    {
        var d = DialogueParser.Parse(Start);

        Assert.Equal("inicio", d.Id);
        Assert.Equal("jefe_vencido", d.Trigger);
        Assert.Equal([new DialogueLine("narrador", "A"), new DialogueLine("lumen", "B")], d.Lines.ToArray());
        Assert.Equal([new DialogueChoice("SI", "rama"), new DialogueChoice("NO", null)], d.Choices.ToArray());
    }

    [Theory]
    [InlineData("id: x\nnarrador: A")]
    [InlineData("---\nnarrador: A")]
    [InlineData("id: x\n---\n")]
    [InlineData("id: x\n---\nsin dos puntos")]
    [InlineData("id: x\n---\n> SI\nnarrador: A")]
    public void Rejects_malformed_dialogues(string text)
    {
        Assert.Throws<FormatException>(() => DialogueParser.Parse(text));
    }

    [Fact]
    public void Runner_goes_line_by_line_and_stops_at_the_choices()
    {
        var runner = new DialogueRunner(All(), "inicio");

        Assert.Equal("A", runner.Line.Text);
        runner.Advance();
        Assert.True(runner.IsChoosing);
        runner.Advance();
        Assert.Equal("B", runner.Line.Text);
        Assert.False(runner.IsFinished);
    }

    [Fact]
    public void A_choice_jumps_to_another_dialogue_and_both_count_as_seen()
    {
        var runner = new DialogueRunner(All(), "inicio");
        runner.Advance();

        runner.Choose(0);
        Assert.Equal("C", runner.Line.Text);
        runner.Advance();

        Assert.True(runner.IsFinished);
        Assert.Equal(["inicio", "rama"], runner.Visited.ToArray());
    }

    [Fact]
    public void A_choice_without_next_ends_the_dialogue()
    {
        var runner = new DialogueRunner(All(), "inicio");
        runner.Advance();

        runner.Choose(1);

        Assert.True(runner.IsFinished);
    }
}
