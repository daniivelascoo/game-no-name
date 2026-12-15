using LaUltimaLlama.Domain.Expeditions;

namespace LaUltimaLlama.Application.Ports;

public sealed record TicketResult(ExpeditionTicket? Ticket, string? Error = null)
{
    public bool IsSuccess => Ticket is not null;
}

/// <summary>Servidor propio: valida el recibo con la tienda y emite un ticket firmado.</summary>
public interface ITicketIssuer
{
    Task<TicketResult> RedeemReceiptAsync(string receipt, CancellationToken ct = default);
    Task<bool> VerifyAsync(ExpeditionTicket ticket, CancellationToken ct = default);
}
