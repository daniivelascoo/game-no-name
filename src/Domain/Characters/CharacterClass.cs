using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Characters;

public enum CharacterRole
{
    Balanced,
    Defender,
    Elementalist,
    Assassin,
    Support,
}

/// <summary>Un Portador elegible en el Umbral: Tilo, Brena, Ix, Nox o Maela.</summary>
public sealed record CharacterClass(
    CharacterClassId Id,
    string Name,
    string Title,
    CharacterRole Role,
    string ResourceName,
    string PassiveId,
    IReadOnlyList<AttackId> StartingAttacks)
{
    /// <summary>Ataque básico del clic izquierdo: sin coste y siempre a mano. No ocupa hueco en la barra.</summary>
    public AttackId? BasicAttack { get; init; }

    /// <summary>Texto de la pasiva para la pantalla de selección.</summary>
    public string PassiveText { get; init; } = "";

    /// <summary>Lo que busca en el Abismo.</summary>
    public string Goal { get; init; } = "";

    /// <summary>Dificultad de 1 a 3.</summary>
    public int Difficulty { get; init; } = 1;

    /// <summary>False mientras el Portador está diseñado pero no implementado.</summary>
    public bool IsAvailable { get; init; } = true;
}
