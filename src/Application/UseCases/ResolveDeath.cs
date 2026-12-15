using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Domain.Expeditions;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Application.UseCases;

/// <summary>Al morir: cierra la expedición, borra lo temporal y devuelve el resumen con el precio para seguir.</summary>
public sealed record DeathScreen(DeathSummary Summary, Price ExpeditionPrice, bool HasUnusedTicket, int Seed);

public sealed class ResolveDeath(ISaveRepository saves, IPurchaseService purchases, IEventBus events, IClock clock)
{
    public async Task<Result<DeathScreen>> ExecuteAsync(
        Expedition expedition, string killedBy, int killerLevel, CancellationToken ct = default)
    {
        var summary = expedition.Die(killedBy, killerLevel, clock.Now);
        if (!summary.IsSuccess) return Result<DeathScreen>.Fail(summary.Error!);

        await saves.DeleteExpeditionAsync(ct);
        events.Publish(new PlayerDied(expedition.World, killedBy, killerLevel));

        var order = await saves.LoadOrderAsync(ct);
        var price = await purchases.GetExpeditionPriceAsync(ct);
        var hasTicket = order.Tickets.Any(t => !t.Consumed);
        return Result<DeathScreen>.Ok(new DeathScreen(summary.Value!, price, hasTicket, order.Seed));
    }
}
