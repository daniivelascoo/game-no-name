using LaUltimaLlama.Domain.Ai;
using LaUltimaLlama.Infrastructure.Content;

namespace LaUltimaLlama.Application.Tests;

/// <summary>Revisa que el contenido esté completo. Se ejecutará igual sobre los recursos .tres del juego.</summary>
public class ContentValidationTests
{
    private readonly PrototypeContent _content = new();

    [Fact]
    public void Every_enemy_family_covers_levels_1_to_60()
    {
        foreach (var id in _content.GetWorld(PrototypeContent.Forest).Families)
        {
            var family = _content.GetFamily(id);
            Assert.Equal(1, family.Levels.Min);
            Assert.Equal(60, family.Levels.Max);
            Assert.Equal(3, family.Forms.Count);
        }
    }

    [Fact]
    public void Every_starting_attack_exists_and_is_not_locked()
    {
        foreach (var character in _content.AllCharacters.Where(c => c.IsAvailable))
        {
            Assert.Equal(4, character.StartingAttacks.Count);
            foreach (var attack in character.StartingAttacks)
                Assert.Null(_content.GetAttack(attack).UnlockedBy);
        }
    }

    [Fact]
    public void Every_available_portador_has_a_free_basic_attack_outside_the_bar()
    {
        foreach (var character in _content.AllCharacters.Where(c => c.IsAvailable))
        {
            Assert.NotNull(character.BasicAttack);
            var basic = _content.GetAttack(character.BasicAttack!.Value);
            Assert.True(basic.IsBasic);
            Assert.Equal(0, basic.Cost);
            Assert.DoesNotContain(character.BasicAttack.Value, character.StartingAttacks);
        }
    }

    [Fact]
    public void Every_world_has_advice_for_its_key_damage_types()
    {
        Assert.NotEmpty(_content.GetWorld(PrototypeContent.Forest).AdviceRules);
    }

    [Fact]
    public void Every_enemy_form_has_a_registered_behaviour()
    {
        var brains = BrainRegistry.Default();
        foreach (var form in _content.AllFamilies.SelectMany(f => f.Forms))
            Assert.True(brains.Has(form.BehaviourId), $"{form.Name} usa «{form.BehaviourId}», que no existe.");
    }
}
