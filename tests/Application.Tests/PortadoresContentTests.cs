using LaUltimaLlama.Domain.Loadouts;
using LaUltimaLlama.Domain.Players;
using LaUltimaLlama.Infrastructure.Content;

namespace LaUltimaLlama.Application.Tests;

/// <summary>Los cinco Portadores del GDD §3 están completos y son coherentes.</summary>
public class PortadoresContentTests
{
    private readonly PrototypeContent _content = new();

    [Fact]
    public void There_are_exactly_the_five_portadores_of_the_design()
    {
        Assert.Equal(["Aegis", "Selene", "Hollow", "Wren", "Ash"], _content.AllCharacters.Select(c => c.Name).ToArray());
    }

    [Fact]
    public void Each_portador_has_a_free_basic_attack_four_own_abilities_and_a_known_resource()
    {
        var resources = ResourceRegistry.Default();
        foreach (var character in _content.AllCharacters)
        {
            var basic = _content.GetAttack(character.BasicAttack!.Value);
            Assert.True(basic.IsBasic, character.Name);
            Assert.Equal(0, basic.Cost);
            Assert.Equal(Loadout.ActiveSlots, character.StartingAttacks.Count);
            Assert.All(character.StartingAttacks, id => Assert.False(_content.GetAttack(id).IsBasic));
            Assert.True(resources.Has(character.ResourceId), character.Name);
        }
    }

    [Fact]
    public void No_ability_is_shared_between_two_portadores()
    {
        var all = _content.AllCharacters.SelectMany(c => c.StartingAttacks.Append(c.BasicAttack!.Value)).ToList();

        Assert.Equal(all.Count, all.Distinct().Count());
    }

    [Fact]
    public void Only_wren_dodges_twice()
    {
        Assert.Equal(["Wren"], _content.AllCharacters.Where(c => c.DashCharges == 2).Select(c => c.Name).ToArray());
    }
}
