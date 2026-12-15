namespace LaUltimaLlama.Domain.Shared;

/// <summary>Rango de niveles cerrado, por ejemplo 20–39.</summary>
public readonly record struct LevelRange
{
    public LevelRange(int min, int max)
    {
        if (min < 1) throw new ArgumentOutOfRangeException(nameof(min), "El nivel mínimo es 1.");
        if (max < min) throw new ArgumentException("El máximo no puede ser menor que el mínimo.", nameof(max));
        Min = min;
        Max = max;
    }

    public int Min { get; }
    public int Max { get; }

    public bool Contains(int level) => level >= Min && level <= Max;

    public override string ToString() => $"{Min}–{Max}";
}
