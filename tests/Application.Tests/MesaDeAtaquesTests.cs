using LaUltimaLlama.Application.UseCases;
using LaUltimaLlama.Domain.Loadouts;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Infrastructure.Content;

namespace LaUltimaLlama.Application.Tests;

public class MesaDeAtaquesTests
{
    private static readonly IReadOnlySet<AttackId> Learned =
        new[] { "tajo", "volteo", "lanza_luz", "llamarada", "destello" }.Select(id => new AttackId(id)).ToHashSet();

    [Fact]
    public void Warnings_follow_what_is_equipped_in_the_forest()
    {
        var useCase = new EquipAttack(new PrototypeContent());
        var loadout = new Loadout();
        useCase.Execute(loadout, 0, new AttackId("tajo"), Learned, PrototypeContent.Forest);
        useCase.Execute(loadout, 1, new AttackId("volteo"), Learned, PrototypeContent.Forest);
        var view = useCase.Execute(loadout, 2, new AttackId("llamarada"), Learned, PrototypeContent.Forest);

        Assert.True(view.IsSuccess);
        var warning = Assert.Single(view.Value!.Advice);
        Assert.StartsWith("Sin Perforación", warning.Message);

        var fixedView = useCase.Execute(loadout, 3, new AttackId("lanza_luz"), Learned, PrototypeContent.Forest);
        Assert.Empty(fixedView.Value!.Advice);
    }
}
