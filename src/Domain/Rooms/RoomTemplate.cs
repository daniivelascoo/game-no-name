using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Rooms;

public enum RoomType
{
    Start,
    Combat,
    Treasure,
    Boss,
}

/// <summary>Qué hay en cada casilla de una sala.</summary>
public enum TileKind
{
    /// <summary>Fuera de la sala: bosque espeso. No se puede pisar.</summary>
    Void,
    Floor,
    TallGrass,
    Moss,
    /// <summary>Árbol o arbusto dentro de la sala. Bloquea el paso.</summary>
    Wall,
    Rock,
    Water,
    Door,
}

public static class TileKindExtensions
{
    public static bool IsWalkable(this TileKind kind) =>
        kind is TileKind.Floor or TileKind.TallGrass or TileKind.Moss or TileKind.Door;
}

/// <summary>Una salida de la sala: las casillas de puerta en un lado y la dirección hacia la sala vecina.</summary>
public sealed record DoorSocket(Direction Direction, IReadOnlyList<GridPos> Tiles)
{
    /// <summary>Casilla del suelo justo dentro de la puerta: donde aparece el jugador al entrar por ella.</summary>
    public GridPos Entry => Tiles[0].Step(Direction.Opposite());
}

/// <summary>
/// Plantilla de sala. La forma no tiene por qué ser rectangular: es una máscara de casillas.
/// Las puertas que no se usan en un mapa concreto se convierten en bosque.
/// </summary>
public sealed class RoomTemplate
{
    internal RoomTemplate(
        string id,
        string name,
        RoomType type,
        TileKind[,] tiles,
        IReadOnlyList<DoorSocket> doors,
        IReadOnlyList<GridPos> enemySpawns,
        GridPos? playerStart,
        GridPos? bossSpawn,
        IReadOnlyList<GridPos> chests,
        IReadOnlyList<GridPos> runes)
    {
        Id = id;
        Name = name;
        Type = type;
        Tiles = tiles;
        Doors = doors;
        EnemySpawns = enemySpawns;
        PlayerStart = playerStart;
        BossSpawn = bossSpawn;
        Chests = chests;
        Runes = runes;
    }

    public string Id { get; }
    public string Name { get; }
    public RoomType Type { get; }
    public TileKind[,] Tiles { get; }
    public int Width => Tiles.GetLength(0);
    public int Height => Tiles.GetLength(1);
    public IReadOnlyList<DoorSocket> Doors { get; }
    public IReadOnlyList<GridPos> EnemySpawns { get; }
    public GridPos? PlayerStart { get; }
    public GridPos? BossSpawn { get; }
    public IReadOnlyList<GridPos> Chests { get; }
    public IReadOnlyList<GridPos> Runes { get; }

    public IReadOnlySet<Direction> DoorDirections => Doors.Select(d => d.Direction).ToHashSet();

    public TileKind At(GridPos p) =>
        p.X >= 0 && p.Y >= 0 && p.X < Width && p.Y < Height ? Tiles[p.X, p.Y] : TileKind.Void;

    public DoorSocket Door(Direction direction) => Doors.First(d => d.Direction == direction);

    /// <summary>Número de casillas pisables. Sirve para comprobar que la sala no esté vacía ni partida.</summary>
    public int WalkableCount
    {
        get
        {
            var count = 0;
            foreach (var t in Tiles) if (t.IsWalkable()) count++;
            return count;
        }
    }
}
