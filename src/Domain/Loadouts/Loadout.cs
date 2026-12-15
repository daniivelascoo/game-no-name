using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Loadouts;

/// <summary>
/// Configuración de un Portador: 4 ataques activos, 1 definitivo, 2 reliquias y 3 pociones.
/// Solo guarda y valida; los avisos los da <see cref="LoadoutAdvisor"/>.
/// </summary>
public sealed class Loadout
{
    public const int ActiveSlots = 4;
    public const int RelicSlots = 2;
    public const int PotionSlots = 3;

    private readonly AttackId?[] _active = new AttackId?[ActiveSlots];
    private readonly List<string> _relics = [];
    private readonly List<string> _potions = [];

    public IReadOnlyList<AttackId?> Active => _active;
    public AttackId? Ultimate { get; private set; }
    public IReadOnlyList<string> Relics => _relics;
    public IReadOnlyList<string> Potions => _potions;

    /// <summary>Equipa un ataque aprendido en un hueco. Si ya estaba en otro, intercambia los dos huecos.</summary>
    public Result Equip(int slot, AttackId attack, IReadOnlySet<AttackId> learned)
    {
        if (slot is < 0 or >= ActiveSlots) return Result.Fail($"El hueco {slot + 1} no existe.");
        if (!learned.Contains(attack)) return Result.Fail("Ese ataque todavía no está aprendido.");

        var current = Array.IndexOf(_active, attack);
        if (current >= 0) _active[current] = _active[slot];
        _active[slot] = attack;
        return Result.Ok();
    }

    public void Unequip(int slot)
    {
        if (slot is >= 0 and < ActiveSlots) _active[slot] = null;
    }

    public Result SetUltimate(AttackId attack, IReadOnlySet<AttackId> learnedUltimates)
    {
        if (!learnedUltimates.Contains(attack)) return Result.Fail("Ese definitivo todavía no está aprendido.");
        Ultimate = attack;
        return Result.Ok();
    }

    public Result SetRelics(IReadOnlyList<string> relics) => Fill(_relics, relics, RelicSlots, "reliquias");

    public Result SetPotions(IReadOnlyList<string> potions) => Fill(_potions, potions, PotionSlots, "pociones");

    private static Result Fill(List<string> target, IReadOnlyList<string> items, int max, string what)
    {
        if (items.Count > max) return Result.Fail($"Solo caben {max} {what}.");
        target.Clear();
        target.AddRange(items);
        return Result.Ok();
    }
}
