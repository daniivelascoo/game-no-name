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

    public async Task<ExpeditionSave?> LoadExpeditionAsync(CancellationToken ct = default)
    {
        if (await ReadAsync<ExpeditionSave>(ExpeditionPath, ct) is not { } save) return null;
        if (save.Version >= ExpeditionSave.CurrentVersion) return save;
        // v1 → v2: el Portador retirado pasa al nuevo (D-033).
        var migrated = save with { Version = ExpeditionSave.CurrentVersion, CharacterId = RetiredCharacters.Replace(save.CharacterId) };
        await SaveExpeditionAsync(migrated, ct);
        return migrated;
    }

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
    /// v2 → v3: el progreso de los Portadores retirados pasa a los nuevos (D-033); si dos caen en el mismo,
    /// se queda el primero.
    /// v3 → v4: aparecen los diálogos vistos (ninguno).
    /// </summary>
    private async Task<OrderSave> MigrateAsync(OrderSave save, CancellationToken ct)
    {
        while (save.Version != OrderSave.CurrentVersion)
        {
            save = save.Version switch
            {
                1 => save with { Version = 2, Seed = (await LoadExpeditionAsync(ct))?.Seed ?? 0 },
                2 => save with
                {
                    Version = 3,
                    Characters = save.Characters
                        .Select(c => c with { CharacterId = RetiredCharacters.Replace(c.CharacterId) })
                        .DistinctBy(c => c.CharacterId).ToList(),
                },
                3 => save with { Version = 4, SeenDialogues = save.SeenDialogues ?? [] },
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
