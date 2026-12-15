using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Application.UseCases;

/// <summary>
/// Pulsar «Pagar 0,99 €»: la tienda cobra, el servidor valida el recibo y el ticket se guarda en la Orden.
/// Si la app se cierra a mitad, <see cref="RecoverAsync"/> entrega las compras pendientes al volver.
/// </summary>
public sealed class PurchaseExpedition(IPurchaseService purchases, ITicketIssuer issuer, ISaveRepository saves)
{
    public async Task<Result> ExecuteAsync(CancellationToken ct = default)
    {
        var purchase = await purchases.BuyExpeditionAsync(ct);
        return purchase.Status switch
        {
            PurchaseStatus.Completed when purchase.Receipt is { } receipt => await RedeemAsync(receipt, ct),
            PurchaseStatus.Cancelled => Result.Fail("Compra cancelada."),
            PurchaseStatus.Pending => Result.Fail("La tienda está procesando el pago. Te avisaremos al terminar."),
            _ => Result.Fail(purchase.Error ?? "No se ha podido completar la compra."),
        };
    }

    public async Task<int> RecoverAsync(CancellationToken ct = default)
    {
        var delivered = 0;
        foreach (var receipt in await purchases.GetUndeliveredReceiptsAsync(ct))
        {
            if ((await RedeemAsync(receipt, ct)).IsSuccess) delivered++;
        }
        return delivered;
    }

    private async Task<Result> RedeemAsync(string receipt, CancellationToken ct)
    {
        var ticket = await issuer.RedeemReceiptAsync(receipt, ct);
        if (!ticket.IsSuccess) return Result.Fail(ticket.Error ?? "El recibo no es válido.");

        var order = await saves.LoadOrderAsync(ct);
        await saves.SaveOrderAsync(order with { Tickets = [.. order.Tickets, ticket.Ticket!] }, ct);
        return Result.Ok();
    }
}
