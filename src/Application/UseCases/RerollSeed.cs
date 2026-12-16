using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Application.UseCases;

/// <summary>
/// «Reiniciar semilla» en la pantalla de muerte: la próxima expedición tendrá un mapa nuevo.
/// Como todo reinicio, cuesta una expedición: solo se permite con un ticket pagado y sin usar.
/// </summary>
public sealed class RerollSeed(ISaveRepository saves, ISeedSource seeds)
{
    public async Task<Result<int>> ExecuteAsync(CancellationToken ct = default)
    {
        var order = await saves.LoadOrderAsync(ct);
        if (!order.Tickets.Any(t => !t.Consumed))
            return Result<int>.Fail("ERROR_REROLL_NEEDS_PAYMENT");
        if (await saves.LoadExpeditionAsync(ct) is not null)
            return Result<int>.Fail("ERROR_REROLL_ONLY_AFTER_DEATH");

        var seed = seeds.NewSeed();
        while (seed == order.Seed) seed = seeds.NewSeed();
        await saves.SaveOrderAsync(order with { Seed = seed }, ct);
        return Result<int>.Ok(seed);
    }
}
