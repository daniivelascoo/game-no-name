using LaUltimaLlama.Domain.Loadouts;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Tests;

public class LoadoutTests
{
    private static readonly AttackId Tajo = new("tajo");
    private static readonly AttackId Volteo = new("volteo");
    private static readonly AttackId Raices = new("raices");
    private static readonly IReadOnlySet<AttackId> Learned = new HashSet<AttackId> { Tajo, Volteo };

    [Fact]
    public void Equipping_a_learned_attack_fills_the_slot()
    {
        var loadout = new Loadout();

        var result = loadout.Equip(0, Tajo, Learned);

        Assert.True(result.IsSuccess);
        Assert.Equal(Tajo, loadout.Active[0]);
    }

    [Fact]
    public void Equipping_an_attack_already_in_another_slot_swaps_them()
    {
        var loadout = new Loadout();
        loadout.Equip(0, Tajo, Learned);
        loadout.Equip(1, Volteo, Learned);

        loadout.Equip(0, Volteo, Learned);

        Assert.Equal(Volteo, loadout.Active[0]);
        Assert.Equal(Tajo, loadout.Active[1]);
    }

    [Fact]
    public void Locked_attacks_cannot_be_equipped()
    {
        var result = new Loadout().Equip(0, Raices, Learned);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public void Only_four_active_slots_exist()
    {
        Assert.False(new Loadout().Equip(4, Tajo, Learned).IsSuccess);
    }

    [Fact]
    public void Only_three_potions_fit()
    {
        Assert.False(new Loadout().SetPotions(["vida", "vida", "antidoto", "aceite"]).IsSuccess);
    }

    [Fact]
    public void Advisor_warns_about_each_missing_damage_type()
    {
        var advisor = new LoadoutAdvisor(
        [
            new RequiresDamageTypeRule(DamageType.Impact, "Sin Impacto"),
            new RequiresDamageTypeRule(DamageType.Fire, "Sin Fuego"),
        ]);

        var advice = advisor.Advise([DamageType.Fire, DamageType.Slash]);

        Assert.Single(advice);
        Assert.Equal("Sin Impacto", advice[0].Message);
    }
}
