using LaUltimaLlama.Application.Ports;

namespace LaUltimaLlama.Infrastructure.Purchases;

// Adaptadores de cada tienda. Están vacíos a propósito: la librería concreta para cada una
// (Steamworks, Google Play Billing, StoreKit) se elige y se prueba al montar el proyecto en Godot.
// El resto del juego ya funciona contra IPurchaseService, así que añadirlos no toca la lógica.

/// <summary>Steam: microtransacciones que inicia y cierra el servidor propio.</summary>
public sealed class SteamPurchaseService : IPurchaseService
{
    public Task<Price> GetExpeditionPriceAsync(CancellationToken ct = default) => throw Pending();
    public Task<PurchaseResult> BuyExpeditionAsync(CancellationToken ct = default) => throw Pending();
    public Task<IReadOnlyList<string>> GetUndeliveredReceiptsAsync(CancellationToken ct = default) => throw Pending();

    private static NotImplementedException Pending() => new("Pendiente: integrar Steamworks (microtransacciones).");
}

/// <summary>Android: Google Play Billing, producto consumible «expedition_ticket».</summary>
public sealed class GooglePlayPurchaseService : IPurchaseService
{
    public Task<Price> GetExpeditionPriceAsync(CancellationToken ct = default) => throw Pending();
    public Task<PurchaseResult> BuyExpeditionAsync(CancellationToken ct = default) => throw Pending();
    public Task<IReadOnlyList<string>> GetUndeliveredReceiptsAsync(CancellationToken ct = default) => throw Pending();

    private static NotImplementedException Pending() => new("Pendiente: integrar Google Play Billing.");
}

/// <summary>iOS: StoreKit, compra consumible «expedition_ticket».</summary>
public sealed class AppStorePurchaseService : IPurchaseService
{
    public Task<Price> GetExpeditionPriceAsync(CancellationToken ct = default) => throw Pending();
    public Task<PurchaseResult> BuyExpeditionAsync(CancellationToken ct = default) => throw Pending();
    public Task<IReadOnlyList<string>> GetUndeliveredReceiptsAsync(CancellationToken ct = default) => throw Pending();

    private static NotImplementedException Pending() => new("Pendiente: integrar StoreKit.");
}
