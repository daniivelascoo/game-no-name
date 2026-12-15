using LaUltimaLlama.Application.Saves;

namespace LaUltimaLlama.Application.Ports;

/// <summary>Guardado de la Orden (permanente) y de la expedición en curso (temporal).</summary>
public interface ISaveRepository
{
    Task<OrderSave> LoadOrderAsync(CancellationToken ct = default);
    Task SaveOrderAsync(OrderSave save, CancellationToken ct = default);
    Task<ExpeditionSave?> LoadExpeditionAsync(CancellationToken ct = default);
    Task SaveExpeditionAsync(ExpeditionSave save, CancellationToken ct = default);
    Task DeleteExpeditionAsync(CancellationToken ct = default);
}
