using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Application.Saves;
using LaUltimaLlama.Domain.Expeditions;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Application.UseCases;

/// <summary>Expedición recién empezada y la semilla con la que se genera su mapa.</summary>
public sealed record StartedExpedition(Expedition Expedition, int Seed);

/// <summary>
/// «Comenzar expedición» tras elegir Portador. La primera es gratis; las siguientes necesitan un ticket
/// válido sin usar (se consigue al pagar en la pantalla de muerte) y lo consumen.
/// Siempre usa la semilla guardada de la Orden; si aún no hay ninguna, crea la primera.
/// </summary>
public sealed class StartExpedition(ISaveRepository saves, ITicketIssuer issuer, IContentCatalog content, IClock clock, ISeedSource seeds)
{
    public async Task<Result<StartedExpedition>> ExecuteAsync(
        CharacterClassId character, WorldId world, CancellationToken ct = default)
    {
        // Los cinco Portadores están disponibles desde el principio (D-016); solo se rechaza un id desconocido.
        if (content.AllCharacters.All(c => c.Id != character))
            return Result<StartedExpedition>.Fail("Ese Portador no existe.");
        var order = await saves.LoadOrderAsync(ct);

        var isFirst = order.ExpeditionsStarted == 0;
        var ticket = order.Tickets.FirstOrDefault(t => !t.Consumed);
        if (!isFirst)
        {
            if (ticket is null) return Result<StartedExpedition>.Fail("Necesitas reavivar la llama para empezar otra expedición.");
            if (!await issuer.VerifyAsync(ticket, ct)) return Result<StartedExpedition>.Fail("El ticket no es válido.");
        }

        var seed = order.Seed != 0 ? order.Seed : seeds.NewSeed();
        var number = order.ExpeditionsStarted + 1;
        var expedition = new Expedition(number, character, world, clock.Now);

        var tickets = isFirst ? order.Tickets : order.Tickets.Select(t => t == ticket ? t.Consume() : t).ToList();
        await saves.SaveOrderAsync(order with
        {
            Version = OrderSave.CurrentVersion, ExpeditionsStarted = number, Tickets = tickets, Seed = seed,
        }, ct);
        await saves.SaveExpeditionAsync(new ExpeditionSave(
            ExpeditionSave.CurrentVersion, number, character.Value, world.Value, expedition.CurrentRoom, expedition.StartedAt, 0, 0, 0, [], 0, seed), ct);

        return Result<StartedExpedition>.Ok(new StartedExpedition(expedition, seed));
    }
}
