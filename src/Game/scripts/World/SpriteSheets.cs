using Godot;

namespace LaUltimaLlama.Game.World;

/// <summary>Construye las animaciones (SpriteFrames) a partir de las hojas de sprites del arte.</summary>
public static class SpriteSheets
{
    private static readonly Dictionary<string, SpriteFrames> Cache = [];

    /// <summary>
    /// Portador: 3 filas (abajo, arriba, lado) × 5 columnas (quieto, respirar, paso A, quieto, paso B).
    /// Las hojas salen de tools/art/heroes_anim.py.
    /// </summary>
    public static SpriteFrames Hero(string id)
    {
        if (Cache.TryGetValue(id, out var cached)) return cached;
        var sheet = GD.Load<Texture2D>($"res://art/heroes/{id}_sheet.png");
        var fw = sheet.GetWidth() / 5;
        var fh = sheet.GetHeight() / 3;
        var frames = new SpriteFrames();
        frames.RemoveAnimation("default");
        string[] dirs = ["down", "up", "side"];
        for (var row = 0; row < 3; row++)
        {
            Add(frames, $"idle_{dirs[row]}", sheet, fw, fh, row, [0, 1], 2.5f);
            Add(frames, $"walk_{dirs[row]}", sheet, fw, fh, row, [2, 3, 4, 3], 9f);
        }
        return Cache[id] = frames;
    }

    /// <summary>Enemigo: una fila de 6 fotogramas (reposo ×2, caminar ×4).</summary>
    public static SpriteFrames Enemy(string name)
    {
        if (Cache.TryGetValue(name, out var cached)) return cached;
        var sheet = GD.Load<Texture2D>($"res://art/enemies/{name}_sheet.png");
        var fw = sheet.GetWidth() / 6;
        var fh = sheet.GetHeight();
        var frames = new SpriteFrames();
        frames.RemoveAnimation("default");
        Add(frames, "idle", sheet, fw, fh, 0, [0, 1], 2f);
        Add(frames, "walk", sheet, fw, fh, 0, [2, 3, 4, 5], 7f);
        return Cache[name] = frames;
    }

    private static void Add(SpriteFrames frames, string anim, Texture2D sheet, int fw, int fh, int row, int[] columns, float fps)
    {
        frames.AddAnimation(anim);
        frames.SetAnimationSpeed(anim, fps);
        frames.SetAnimationLoop(anim, true);
        foreach (var c in columns)
            frames.AddFrame(anim, new AtlasTexture { Atlas = sheet, Region = new Rect2(c * fw, row * fh, fw, fh) });
    }
}
