using Godot;

namespace LaUltimaLlama.Game.World;

/// <summary>Texturas de efectos compartidas.</summary>
public static class Fx
{
    private static Texture2D? _light, _soft, _orb, _slash, _roots;

    public static Texture2D Light => _light ??= GD.Load<Texture2D>("res://art/fx/light.png");
    public static Texture2D Soft => _soft ??= GD.Load<Texture2D>("res://art/fx/soft.png");
    public static Texture2D Orb => _orb ??= GD.Load<Texture2D>("res://art/fx/orb.png");
    public static Texture2D Slash => _slash ??= GD.Load<Texture2D>("res://art/fx/slash.png");
    public static Texture2D Roots => _roots ??= GD.Load<Texture2D>("res://art/fx/roots.png");

    public static Texture2D Sprite(string name) => GD.Load<Texture2D>($"res://art/sprites/{name}.png");
}
