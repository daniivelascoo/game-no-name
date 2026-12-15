using LaUltimaLlama.Domain.Expeditions;
using LaUltimaLlama.Domain.Loadouts;
using LaUltimaLlama.Domain.Players;
using LaUltimaLlama.Domain.Rooms;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Game.World;

/// <summary>Estado de la expedición en curso: mapa, salas visitadas y despejadas, jugador y configuración.</summary>
public sealed class RunState(Expedition expedition, FloorPlan plan, Player player, Loadout loadout, IReadOnlySet<AttackId> learned, AttackId? basic)
{
    /// <summary>Ataque básico del Portador (clic izquierdo). No está en la barra.</summary>
    public AttackId? Basic { get; } = basic;

    public Expedition Expedition { get; } = expedition;
    public FloorPlan Plan { get; } = plan;
    public Player Player { get; } = player;
    public Loadout Loadout { get; } = loadout;
    public IReadOnlySet<AttackId> Learned { get; } = learned;
    public GridPos Current { get; set; } = plan.Start;
    public HashSet<GridPos> Visited { get; } = [plan.Start];
    public HashSet<GridPos> Cleared { get; } = [];
    public HashSet<GridPos> ChestsOpened { get; } = [];
    public bool BossDefeated { get; set; }

    public PlannedRoom Room => Plan[Current];

    public bool IsCleared(GridPos cell) =>
        Cleared.Contains(cell) || Plan[cell].Type is RoomType.Start or RoomType.Treasure;

    /// <summary>Salas que se ven en el minimapa: las visitadas y sus vecinas.</summary>
    public IEnumerable<GridPos> Known =>
        Visited.Concat(Visited.SelectMany(c => Plan[c].Doors.Select(c.Step))).Distinct();
}
