using LaUltimaLlama.Application.Ports;

namespace LaUltimaLlama.Infrastructure.Purchases;

/// <summary>Tienda de mentira para el editor y las pruebas. Nunca se incluye en una versión publicada.</summary>
public sealed class FakePurchaseService(PurchaseStatus outcome = PurchaseStatus.Completed) : IPurchaseService
{
    private readonly List<string> _undelivered = [];

    public Task<Price> GetExpeditionPriceAsync(CancellationToken ct = default) =>
        Task.FromResult(new Price(0.99m, "EUR", "0,99 €"));

    public Task<PurchaseResult> BuyExpeditionAsync(CancellationToken ct = default) =>
        Task.FromResult(outcome == PurchaseStatus.Completed
            ? new PurchaseResult(PurchaseStatus.Completed, $"fake-receipt-{Guid.NewGuid():N}")
            : new PurchaseResult(outcome));

    /// <summary>Simula una compra que la tienda cobró pero que el juego no llegó a entregar.</summary>
    public void AddUndelivered(string receipt) => _undelivered.Add(receipt);

    public Task<IReadOnlyList<string>> GetUndeliveredReceiptsAsync(CancellationToken ct = default)
    {
        IReadOnlyList<string> copy = [.. _undelivered];
        _undelivered.Clear();
        return Task.FromResult(copy);
    }
}
