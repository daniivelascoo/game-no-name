namespace LaUltimaLlama.Domain.Shared;

public enum Direction
{
    North,
    East,
    South,
    West,
}

public static class DirectionExtensions
{
    public static readonly IReadOnlyList<Direction> All = [Direction.North, Direction.East, Direction.South, Direction.West];

    public static Direction Opposite(this Direction d) => d switch
    {
        Direction.North => Direction.South,
        Direction.South => Direction.North,
        Direction.East => Direction.West,
        Direction.West => Direction.East,
        _ => throw new ArgumentOutOfRangeException(nameof(d)),
    };

    public static GridPos Delta(this Direction d) => d switch
    {
        Direction.North => new(0, -1),
        Direction.South => new(0, 1),
        Direction.East => new(1, 0),
        Direction.West => new(-1, 0),
        _ => throw new ArgumentOutOfRangeException(nameof(d)),
    };
}

/// <summary>Posición entera en una rejilla: casillas dentro de una sala o salas dentro del mapa del mundo.</summary>
public readonly record struct GridPos(int X, int Y)
{
    public GridPos Step(Direction d) => this + d.Delta();

    public static GridPos operator +(GridPos a, GridPos b) => new(a.X + b.X, a.Y + b.Y);

    public int ManhattanTo(GridPos other) => Math.Abs(X - other.X) + Math.Abs(Y - other.Y);

    public override string ToString() => $"({X},{Y})";
}
