using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Domain.Loadouts;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Application.UseCases;

/// <summary>Lo que necesita la Mesa de Ataques tras cada cambio: la configuración y los avisos.</summary>
public sealed record LoadoutView(IReadOnlyList<AttackId?> Active, IReadOnlyList<LoadoutAdvice> Advice);

/// <summary>Caso de uso de la Mesa de Ataques: equipar un ataque y recalcular los avisos del mundo.</summary>
public sealed class EquipAttack(IContentCatalog content)
{
    public Result<LoadoutView> Execute(
        Loadout loadout, int slot, AttackId attack, IReadOnlySet<AttackId> learned, WorldId world)
    {
        var result = loadout.Equip(slot, attack, learned);
        if (!result.IsSuccess) return Result<LoadoutView>.Fail(result.Error!);
        return Result<LoadoutView>.Ok(Describe(loadout, world));
    }

    public LoadoutView Describe(Loadout loadout, WorldId world)
    {
        var types = loadout.Active
            .OfType<AttackId>()
            .Select(id => content.GetAttack(id).Type)
            .ToHashSet();
        var advisor = new LoadoutAdvisor(content.GetWorld(world).AdviceRules);
        return new LoadoutView(loadout.Active, advisor.Advise(types));
    }
}
