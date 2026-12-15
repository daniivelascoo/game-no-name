using LaUltimaLlama.Domain.Expeditions;

namespace LaUltimaLlama.Application.Saves;

/// <summary>Progreso de un Portador que se conserva entre muertes.</summary>
public sealed record CharacterProgress(
    string CharacterId,
    IReadOnlyList<string> LearnedAttacks,
    IReadOnlyList<string> LearnedUltimates,
    IReadOnlyList<string> Relics,
    IReadOnlyList<string> EquippedAttacks);

/// <summary>Guardado permanente de la Orden.</summary>
public sealed record OrderSave(
    int Version,
    int ExpeditionsStarted,
    IReadOnlyList<CharacterProgress> Characters,
    IReadOnlyList<string> DiscoveredWeaknesses,
    IReadOnlyList<string> DefeatedBosses,
    IReadOnlyList<ExpeditionTicket> Tickets)
{
    public const int CurrentVersion = 1;

    public static OrderSave New() => new(CurrentVersion, 0, [], [], [], []);
}

/// <summary>Guardado temporal de la expedición en curso. Se borra al morir.</summary>
public sealed record ExpeditionSave(
    int Version,
    int Number,
    string CharacterId,
    string WorldId,
    string CurrentRoom,
    DateTimeOffset StartedAt,
    int RoomsCleared,
    int EnemiesDefeated,
    int GuardsBroken,
    IReadOnlyList<string> Potions,
    int Coins,
    int Seed);
