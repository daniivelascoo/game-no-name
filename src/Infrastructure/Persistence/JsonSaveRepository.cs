using System.Text.Json;
using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Application.Saves;

namespace LaUltimaLlama.Infrastructure.Persistence;

/// <summary>
/// Guarda en JSON dentro de una carpeta. En Godot se le pasa la ruta de «user://».
/// La subida a la nube de cada tienda se hará con un decorador sobre esta clase.
/// </summary>
public sealed class JsonSaveRepository(string folder) : ISaveRepository
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    private string OrderPath => Path.Combine(folder, "orden.json");
    private string ExpeditionPath => Path.Combine(folder, "expedicion.json");

    public async Task<OrderSave> LoadOrderAsync(CancellationToken ct = default) =>
        await ReadAsync<OrderSave>(OrderPath, ct) is { } save ? Migrate(save) : OrderSave.New();

    public Task SaveOrderAsync(OrderSave save, CancellationToken ct = default) => WriteAsync(OrderPath, save, ct);

    public Task<ExpeditionSave?> LoadExpeditionAsync(CancellationToken ct = default) =>
        ReadAsync<ExpeditionSave>(ExpeditionPath, ct);

    public Task SaveExpeditionAsync(ExpeditionSave save, CancellationToken ct = default) =>
        WriteAsync(ExpeditionPath, save, ct);

    public Task DeleteExpeditionAsync(CancellationToken ct = default)
    {
        if (File.Exists(ExpeditionPath)) File.Delete(ExpeditionPath);
        return Task.CompletedTask;
    }

    /// <summary>Aquí se encadenan las migraciones cuando cambie el formato (v1 → v2…).</summary>
    private static OrderSave Migrate(OrderSave save) => save.Version switch
    {
        OrderSave.CurrentVersion => save,
        _ => throw new InvalidDataException($"Versión de guardado desconocida: {save.Version}."),
    };

    private static async Task<T?> ReadAsync<T>(string path, CancellationToken ct)
    {
        if (!File.Exists(path)) return default;
        await using var stream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<T>(stream, Options, ct);
    }

    private async Task WriteAsync<T>(string path, T value, CancellationToken ct)
    {
        Directory.CreateDirectory(folder);
        var temp = path + ".tmp";
        await using (var stream = File.Create(temp))
            await JsonSerializer.SerializeAsync(stream, value, Options, ct);
        File.Move(temp, path, overwrite: true); // escribir y renombrar: un corte no deja el guardado a medias
    }
}
