using LaUltimaLlama.Domain.Expeditions;

namespace LaUltimaLlama.Application.Saves;

/// <summary>Progreso de un Portador que se conserva entre muertes.</summary>
public sealed record CharacterProgress(
    string CharacterId,
    IReadOnlyList<string> LearnedAttacks,
    IReadOnlyList<string> LearnedUltimates,
    IReadOnlyList<string> Relics,
    IReadOnlyList<string> EquippedAttacks);

/// <summary>
/// Guardado permanente de la Orden. <see cref="Seed"/> es la semilla del mapa: se mantiene entre muertes
/// y solo cambia cuando el jugador elige «Reiniciar semilla» (0 = aún no hay ninguna).
/// <see cref="SeenDialogues"/>: diálogos de la historia ya vistos (v4).
/// </summary>
public sealed record OrderSave(
    int Version,
    int ExpeditionsStarted,
    IReadOnlyList<CharacterProgress> Characters,
    IReadOnlyList<string> DiscoveredWeaknesses,
    IReadOnlyList<string> DefeatedBosses,
    IReadOnlyList<ExpeditionTicket> Tickets,
    int Seed = 0,
    IReadOnlyList<string>? SeenDialogues = null)
{
    public const int CurrentVersion = 4;

    public static OrderSave New() => new(CurrentVersion, 0, [], [], [], [], 0, []);
}

/// <summary>Guardado temporal de la expedición en curso. Se borra al morir.</summary>
/// <remarks>Versión 2: los Portadores son Aegis, Selene, Hollow, Wren y Ash (D-033).</remarks>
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
    int Seed)
{
    public const int CurrentVersion = 2;
}

/// <summary>
/// Los Portadores antiguos (Tilo, Brena, Ix, Nox y Maela) se sustituyeron por los nuevos (D-033). Al migrar un
/// guardado, cada uno pasa al Portador nuevo que más se le parece.
/// </summary>
public static class RetiredCharacters
{
    private static readonly Dictionary<string, string> Replacements = new()
    {
        ["tilo"] = "aegis", ["brena"] = "aegis", ["ix"] = "selene", ["nox"] = "wren", ["maela"] = "ash",
    };

    public static string Replace(string characterId) => Replacements.GetValueOrDefault(characterId, characterId);
}
