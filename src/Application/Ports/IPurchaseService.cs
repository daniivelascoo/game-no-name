namespace LaUltimaLlama.Application.Ports;

/// <summary>Precio en la moneda local, ya con impuestos, tal como lo devuelve la tienda.</summary>
public sealed record Price(decimal Amount, string Currency, string Display);

public enum PurchaseStatus
{
    Completed,
    Cancelled,
    Pending,
    Failed,
}

/// <summary>Resultado de la tienda. El recibo se valida después en el servidor, nunca en el dispositivo.</summary>
public sealed record PurchaseResult(PurchaseStatus Status, string? Receipt = null, string? Error = null);

/// <summary>
/// Cobro de expediciones. Cada tienda (Steam, Google Play, App Store) tiene su adaptador en Infraestructura.
/// La lógica de muerte solo conoce esta interfaz (inversión de dependencias).
/// </summary>
public interface IPurchaseService
{
    Task<Price> GetExpeditionPriceAsync(CancellationToken ct = default);
    Task<PurchaseResult> BuyExpeditionAsync(CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetUndeliveredReceiptsAsync(CancellationToken ct = default);
}
