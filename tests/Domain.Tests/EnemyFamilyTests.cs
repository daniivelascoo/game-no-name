using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Enemies;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Tests;

public class EnemyFamilyTests
{
    private static EnemyForm Form(string name, int min, int max) =>
        new(name, new LevelRange(min, max), 20, 2, 10, 1, Resistances.None, "test", StatusSet.Empty);

    private static readonly EnemyFamily Mushrooms = new(new EnemyFamilyId("setas"), "Setas",
        [Form("Brotín", 1, 19), Form("Seta Agria", 20, 39), Form("Rey Moho", 40, 60)]);

    [Theory]
    [InlineData(1, "Brotín")]
    [InlineData(19, "Brotín")]
    [InlineData(20, "Seta Agria")]
    [InlineData(52, "Rey Moho")]
    public void Each_level_gets_its_form(int level, string expected)
    {
        Assert.Equal(expected, Mushrooms.FormFor(level).Name);
    }

    [Fact]
    public void Level_inside_a_form_raises_health_and_guard()
    {
        var weak = Mushrooms.Spawn(20);
        var strong = Mushrooms.Spawn(29);

        Assert.Equal(20, weak.MaxHealth);
        Assert.Equal(38, strong.MaxHealth);
        Assert.True(strong.Guard.Max > weak.Guard.Max);
        Assert.Equal(29, strong.Level);
    }

    [Fact]
    public void Forms_with_a_gap_are_rejected()
    {
        Assert.Throws<ArgumentException>(() =>
            new EnemyFamily(new EnemyFamilyId("x"), "X", [Form("A", 1, 19), Form("B", 21, 40)]));
    }

    [Fact]
    public void Level_outside_the_family_is_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Mushrooms.FormFor(61));
    }
}
