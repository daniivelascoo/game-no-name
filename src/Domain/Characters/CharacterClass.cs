using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Characters;

public enum CharacterRole
{
    Tank,
    Control,
    AreaMage,
    Archer,
    Support,
}

/// <summary>Un Portador elegible en el Umbral: Aegis, Selene, Hollow, Wren o Ash (GDD §3).</summary>
public sealed record CharacterClass(
    CharacterClassId Id,
    string Name,
    string Title,
    CharacterRole Role,
    string ResourceName,
    string PassiveId,
    IReadOnlyList<AttackId> StartingAttacks)
{
    /// <summary>Id del recurso en <c>ResourceRegistry</c>: egida, mana_cristalino, corrupcion, impulso o ascuas.</summary>
    public string ResourceId { get; init; } = "mana_cristalino";

    /// <summary>Esquivas seguidas que puede encadenar (Wren tiene dos).</summary>
    public int DashCharges { get; init; } = 1;

    /// <summary>Ataque básico del clic izquierdo: sin coste y siempre a mano. No ocupa hueco en la barra.</summary>
    public AttackId? BasicAttack { get; init; }

    /// <summary>Texto de la pasiva para la pantalla de selección.</summary>
    public string PassiveText { get; init; } = "";

    /// <summary>Lo que busca en el Abismo. Se definirá con la historia (GDD §13).</summary>
    public string Goal { get; init; } = "";

    /// <summary>Dificultad de 1 a 3.</summary>
    public int Difficulty { get; init; } = 1;
}
