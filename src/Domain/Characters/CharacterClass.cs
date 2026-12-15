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
    IReadOnlyList<AttackId> StartingAttacks);
