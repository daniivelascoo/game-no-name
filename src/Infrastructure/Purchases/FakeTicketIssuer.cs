using System.Security.Cryptography;
using System.Text;
using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Domain.Expeditions;

namespace LaUltimaLlama.Infrastructure.Purchases;

/// <summary>
/// Imita al servidor de tickets en desarrollo: firma con HMAC y rechaza recibos repetidos.
/// En producción, la firma y la validación de recibos ocurren en el servidor y la clave nunca está en el juego.
/// </summary>
public sealed class FakeTicketIssuer(string devKey = "solo-desarrollo") : ITicketIssuer
{
    private readonly HashSet<string> _redeemed = [];

    public Task<TicketResult> RedeemReceiptAsync(string receipt, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(receipt)) return Task.FromResult(new TicketResult(null, "ERROR_RECEIPT_EMPTY"));
        if (!_redeemed.Add(receipt)) return Task.FromResult(new TicketResult(null, "ERROR_RECEIPT_USED"));

        var id = Guid.NewGuid().ToString("N");
        return Task.FromResult(new TicketResult(new ExpeditionTicket(id, Sign(id))));
    }

    public Task<bool> VerifyAsync(ExpeditionTicket ticket, CancellationToken ct = default) =>
        Task.FromResult(!ticket.Consumed && CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(Sign(ticket.Id)), Encoding.UTF8.GetBytes(ticket.Signature)));

    private string Sign(string id) =>
        Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(devKey), Encoding.UTF8.GetBytes(id)));
}
