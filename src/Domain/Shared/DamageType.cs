namespace LaUltimaLlama.Domain.Shared;

/// <summary>Tipos de daño del juego: tres físicos y cinco elementales.</summary>
public enum DamageType
{
    Slash,
    Impact,
    Pierce,
    Fire,
    Frost,
    Lightning,
    Light,
    Poison,
}

public static class DamageTypeExtensions
{
    public static bool IsPhysical(this DamageType type) =>
        type is DamageType.Slash or DamageType.Impact or DamageType.Pierce;
}
