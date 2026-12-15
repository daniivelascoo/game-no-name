using Godot;
using LaUltimaLlama.Domain.Rooms;

namespace LaUltimaLlama.Game.World;

/// <summary>Lee las plantillas de sala (.room) de la carpeta de contenido del juego.</summary>
public static class ContentFiles
{
    public static IReadOnlyList<RoomTemplate> Rooms(string world)
    {
        var folder = $"res://content/worlds/{world}/rooms";
        return DirAccess.GetFilesAt(folder)
            .Where(f => f.EndsWith(".room"))
            .Order()
            .Select(f => RoomTemplateParser.Parse(Godot.FileAccess.GetFileAsString($"{folder}/{f}")))
            .ToList();
    }

    public static RoomTemplate Single(string path) => RoomTemplateParser.Parse(Godot.FileAccess.GetFileAsString(path));
}
