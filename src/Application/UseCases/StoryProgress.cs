using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Domain.Dialogues;

namespace LaUltimaLlama.Application.UseCases;

/// <summary>
/// Qué diálogo toca en cada momento de la partida (GDD §13). Cada diálogo con trigger se ve una sola vez;
/// lo visto se guarda en la Orden y se conserva entre muertes.
/// </summary>
public sealed class StoryProgress(ISaveRepository saves, IReadOnlyList<Dialogue> dialogues)
{
    public IReadOnlyDictionary<string, Dialogue> All { get; } = dialogues.ToDictionary(d => d.Id);

    /// <summary>El primer diálogo aún no visto para ese momento, o null.</summary>
    public async Task<Dialogue?> NextForAsync(string trigger, CancellationToken ct = default)
    {
        var seen = (await saves.LoadOrderAsync(ct)).SeenDialogues ?? [];
        return dialogues.FirstOrDefault(d => d.Trigger == trigger && !seen.Contains(d.Id));
    }

    public async Task MarkSeenAsync(IEnumerable<string> ids, CancellationToken ct = default)
    {
        var order = await saves.LoadOrderAsync(ct);
        var seen = (order.SeenDialogues ?? []).Union(ids).ToList();
        await saves.SaveOrderAsync(order with { SeenDialogues = seen }, ct);
    }
}
