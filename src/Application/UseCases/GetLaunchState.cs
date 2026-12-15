using LaUltimaLlama.Application.Ports;

namespace LaUltimaLlama.Application.UseCases;

/// <summary>Qué toca al abrir el juego.</summary>
public enum LaunchStep
{
    /// <summary>Había una expedición a medias: se continúa sin pagar.</summary>
    Resume,

    /// <summary>Primera partida o pago ya hecho: elegir Portador.</summary>
    ChooseCharacter,

    /// <summary>La llama está apagada: menú de muerte (misma semilla o reiniciar, pagando).</summary>
    Rekindle,
}

public sealed record LaunchState(LaunchStep Step, ResumedExpedition? Resumed, int Seed, Price Price);

/// <summary>Decide la primera pantalla al arrancar según el guardado.</summary>
public sealed class GetLaunchState(ISaveRepository saves, ResumeExpedition resume, IPurchaseService purchases)
{
    public async Task<LaunchState> ExecuteAsync(CancellationToken ct = default)
    {
        var order = await saves.LoadOrderAsync(ct);
        var price = await purchases.GetExpeditionPriceAsync(ct);
        if (await resume.ExecuteAsync(ct) is { } resumed) return new(LaunchStep.Resume, resumed, resumed.Seed, price);
        var canStart = order.ExpeditionsStarted == 0 || order.Tickets.Any(t => !t.Consumed);
        return new(canStart ? LaunchStep.ChooseCharacter : LaunchStep.Rekindle, null, order.Seed, price);
    }
}
