using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Rooms;

/// <summary>Un enemigo que aparecerá en una casilla concreta de la sala.</summary>
public sealed record EnemySpawn(GridPos Tile, EnemyFamilyId Family, int Level);

/// <summary>Una sala colocada en el mapa del mundo, con las puertas que realmente se usan.</summary>
public sealed record PlannedRoom(
    GridPos Cell,
    RoomTemplate Template,
    IReadOnlySet<Direction> Doors,
    int Depth,
    IReadOnlyList<EnemySpawn> Spawns)
{
    public RoomType Type => Template.Type;
}

/// <summary>El mapa de un mundo para una expedición concreta.</summary>
public sealed class FloorPlan(IReadOnlyDictionary<GridPos, PlannedRoom> rooms, GridPos start, GridPos boss, int seed)
{
    public IReadOnlyDictionary<GridPos, PlannedRoom> Rooms { get; } = rooms;
    public GridPos Start { get; } = start;
    public GridPos Boss { get; } = boss;
    public int Seed { get; } = seed;

    public PlannedRoom this[GridPos cell] => Rooms[cell];

    public PlannedRoom Neighbor(GridPos cell, Direction direction) => Rooms[cell.Step(direction)];
}

/// <summary>Ajustes de generación de un mundo. Viven en los datos del mundo.</summary>
public sealed record FloorSettings(
    IReadOnlyList<EnemyFamilyId> Families,
    int RoomCount = 12,
    int BaseLevel = 1,
    int LevelPerDepth = 3,
    int LevelSpread = 2,
    int ExpeditionNumber = 1,
    int LevelPerExpedition = 2,
    int MaxLevel = 60);
