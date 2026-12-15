using LaUltimaLlama.Domain.Rooms;

namespace LaUltimaLlama.Domain.Tests;

/// <summary>Carga las plantillas reales del Bosque desde la carpeta de contenido del juego.</summary>
internal static class RoomContent
{
    public static IReadOnlyList<RoomTemplate> Forest { get; } = Load("bosque");

    private static IReadOnlyList<RoomTemplate> Load(string world)
    {
        var dir = FindRepoRoot(AppContext.BaseDirectory) ?? FindRepoRoot(Directory.GetCurrentDirectory())
                  ?? throw new DirectoryNotFoundException("No se encuentra la carpeta src/Game.");
        var folder = Path.Combine(dir.FullName, "src", "Game", "content", "worlds", world, "rooms");
        return Directory.GetFiles(folder, "*.room").Order().Select(f => RoomTemplateParser.Parse(File.ReadAllText(f))).ToList();
    }

    private static DirectoryInfo? FindRepoRoot(string from)
    {
        var dir = new DirectoryInfo(from);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "src", "Game"))) dir = dir.Parent;
        return dir;
    }
}
