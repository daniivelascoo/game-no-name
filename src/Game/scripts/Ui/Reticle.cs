using Godot;

namespace LaUltimaLlama.Game.Ui;

/// <summary>Mira pixel art que sustituye al cursor durante el juego.</summary>
public partial class Reticle : Node2D
{
    private float _t;

    public override void _Ready() => ZIndex = 50;

    public override void _Process(double delta)
    {
        _t += (float)delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        var gap = 3 + (int)(MathF.Sin(_t * 6) + 1) / 2;
        var ink = new Color("FFE8B0");
        var shadow = new Color(0.04f, 0.03f, 0.06f, 0.8f);
        foreach (var (color, o) in new[] { (shadow, new Vector2(1, 1)), (ink, Vector2.Zero) })
        {
            DrawRect(new Rect2(new Vector2(-gap - 3, 0) + o, new Vector2(3, 1)), color);
            DrawRect(new Rect2(new Vector2(gap + 1, 0) + o, new Vector2(3, 1)), color);
            DrawRect(new Rect2(new Vector2(0, -gap - 3) + o, new Vector2(1, 3)), color);
            DrawRect(new Rect2(new Vector2(0, gap + 1) + o, new Vector2(1, 3)), color);
        }
        DrawRect(new Rect2(0, 0, 1, 1), new Color("FF9A3C"));
    }
}
