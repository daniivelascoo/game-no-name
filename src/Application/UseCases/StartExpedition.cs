using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Application.Saves;
using LaUltimaLlama.Domain.Expeditions;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Application.UseCases;

/// <summary>
/// «Comenzar expedición» en el Umbral. La primera es gratis; las siguientes necesitan un ticket
/// válido sin usar (se consigue al reavivar la llama tras morir) y lo consumen.
/// </summary>
public sealed class StartExpedition(ISaveRepository saves, ITicketIssuer issuer, IContentCatalog content, IClock clock)
{
    public async Task<Result<Expedition>> ExecuteAsync(
        CharacterClassId character, WorldId world, int seed = 0, CancellationToken ct = default)
    {
        _ = content.GetCharacter(character);
        var order = await saves.LoadOrderAsync(ct);

        var isFirst = order.ExpeditionsStarted == 0;
        var ticket = order.Tickets.FirstOrDefault(t => !t.Consumed);
        if (!isFirst)
        {
            if (ticket is null) return Result<Expedition>.Fail("Necesitas reavivar la llama para empezar otra expedición.");
            if (!await issuer.VerifyAsync(ticket, ct)) return Result<Expedition>.Fail("El ticket no es válido.");
        }

        var number = order.ExpeditionsStarted + 1;
        var expedition = new Expedition(number, character, world, clock.Now);

        var tickets = isFirst ? order.Tickets : order.Tickets.Select(t => t == ticket ? t.Consume() : t).ToList();
        await saves.SaveOrderAsync(order with { ExpeditionsStarted = number, Tickets = tickets }, ct);
        await saves.SaveExpeditionAsync(new ExpeditionSave(
            1, number, character.Value, world.Value, expedition.CurrentRoom, expedition.StartedAt, 0, 0, 0, [], 0, seed), ct);

        return Result<Expedition>.Ok(expedition);
    }
}
