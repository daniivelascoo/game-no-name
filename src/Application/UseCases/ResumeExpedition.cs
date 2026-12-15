using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Domain.Expeditions;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Application.UseCases;

/// <summary>Expedición recuperada y la semilla para volver a generar el mismo mapa.</summary>
public sealed record ResumedExpedition(Expedition Expedition, int Seed);

/// <summary>Al abrir el juego: si había una expedición a medias, se continúa sin pagar.</summary>
public sealed class ResumeExpedition(ISaveRepository saves)
{
    public async Task<ResumedExpedition?> ExecuteAsync(CancellationToken ct = default)
    {
        var save = await saves.LoadExpeditionAsync(ct);
        if (save is null) return null;
        var expedition = Expedition.Restore(
            save.Number, new CharacterClassId(save.CharacterId), new WorldId(save.WorldId), save.StartedAt,
            save.CurrentRoom, save.RoomsCleared, save.EnemiesDefeated, save.GuardsBroken);
        return new ResumedExpedition(expedition, save.Seed);
    }
}
