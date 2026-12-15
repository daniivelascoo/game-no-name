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

    public async Task<OrderSave> LoadOrderAsync(CancellationToken ct = default)
    {
        if (await ReadAsync<OrderSave>(OrderPath, ct) is not { } save) return OrderSave.New();
        var migrated = await MigrateAsync(save, ct);
        if (migrated.Version != save.Version) await SaveOrderAsync(migrated, ct);
        return migrated;
    }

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

    /// <summary>
    /// Migraciones encadenadas: cada paso sube una versión hasta la actual.
    /// v1 → v2: aparece la semilla en la Orden; se toma la de la expedición en curso si la hay.
    /// </summary>
    private async Task<OrderSave> MigrateAsync(OrderSave save, CancellationToken ct)
    {
        while (save.Version != OrderSave.CurrentVersion)
        {
            save = save.Version switch
            {
                1 => save with { Version = 2, Seed = (await LoadExpeditionAsync(ct))?.Seed ?? 0 },
                _ => throw new InvalidDataException($"Versión de guardado desconocida: {save.Version}."),
            };
        }
        return save;
    }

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
