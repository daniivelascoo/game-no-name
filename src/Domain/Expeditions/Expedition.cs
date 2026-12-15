using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Expeditions;

public enum ExpeditionState
{
    InProgress,
    Ended,
}

/// <summary>Resumen que muestra la pantalla de muerte.</summary>
public sealed record DeathSummary(
    int ExpeditionNumber,
    CharacterClassId Character,
    WorldId World,
    string Room,
    TimeSpan Duration,
    int RoomsCleared,
    int EnemiesDefeated,
    int GuardsBroken,
    string KilledBy,
    int KillerLevel);

/// <summary>Una partida desde el Umbral hasta la muerte. Lo que se pierde al morir vive aquí.</summary>
public sealed class Expedition
{
    public Expedition(int number, CharacterClassId character, WorldId world, DateTimeOffset startedAt)
    {
        Number = number;
        Character = character;
        World = world;
        StartedAt = startedAt;
    }

    public int Number { get; }
    public CharacterClassId Character { get; }
    public WorldId World { get; }
    public DateTimeOffset StartedAt { get; }
    public ExpeditionState State { get; private set; } = ExpeditionState.InProgress;
    public string CurrentRoom { get; private set; } = "1-1";
    public int RoomsCleared { get; private set; }
    public int EnemiesDefeated { get; private set; }
    public int GuardsBroken { get; private set; }

    /// <summary>Recupera una expedición guardada al volver a abrir el juego.</summary>
    public static Expedition Restore(
        int number, CharacterClassId character, WorldId world, DateTimeOffset startedAt,
        string room, int roomsCleared, int enemiesDefeated, int guardsBroken) =>
        new(number, character, world, startedAt)
        {
            CurrentRoom = room,
            RoomsCleared = roomsCleared,
            EnemiesDefeated = enemiesDefeated,
            GuardsBroken = guardsBroken,
        };

    public void EnterRoom(string room) => CurrentRoom = room;
    public void RecordRoomCleared() => RoomsCleared++;
    public void RecordEnemyDefeated() => EnemiesDefeated++;
    public void RecordGuardBroken() => GuardsBroken++;

    public Result<DeathSummary> Die(string killedBy, int killerLevel, DateTimeOffset at)
    {
        if (State == ExpeditionState.Ended) return Result<DeathSummary>.Fail("La expedición ya ha terminado.");
        State = ExpeditionState.Ended;
        return Result<DeathSummary>.Ok(new DeathSummary(
            Number, Character, World, CurrentRoom, at - StartedAt,
            RoomsCleared, EnemiesDefeated, GuardsBroken, killedBy, killerLevel));
    }
}
