using Godot;
using LaUltimaLlama.Domain.Characters.Passives;
using LaUltimaLlama.Game.World;

namespace LaUltimaLlama.Game.Portadores;

/// <summary>Anillo del escudo alzado (Bastión) o de la salvaguarda. Decoración.</summary>
public partial class ShieldRing(Color? color = null, float life = 0) : Node2D
{
    private readonly Color _color = color ?? new Color("6AE8FF");
    private float _t;

    public override void _Ready() => ZIndex = 5;

    public override void _Process(double delta)
    {
        _t += (float)delta;
        if (life > 0 && _t > life) QueueFree();
        QueueRedraw();
    }

    public override void _Draw()
    {
        var pulse = 14 + MathF.Sin(_t * 8) * 1.5f;
        DrawArc(Vector2.Zero, pulse, 0, MathF.Tau, 24, _color with { A = 0.85f }, 1.5f);
        DrawArc(Vector2.Zero, pulse - 3, 0, MathF.Tau, 24, _color with { A = 0.35f }, 1f);
    }
}

/// <summary>Dibuja los cristales que ha sembrado Selene en la sala.</summary>
public partial class CrystalsView(CrystalPassive selene) : Node2D
{
    private float _t;

    public override void _Ready() => ZIndex = 4;

    public override void _Process(double delta)
    {
        _t += (float)delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        var ice = new Color("9AE0FF");
        foreach (var c in selene.Garden.Crystals)
        {
            var at = new Vector2(c.X, c.Y);
            var h = 5 + MathF.Sin(_t * 3 + c.X) * 0.5f;
            DrawColoredPolygon([at + new Vector2(0, -h), at + new Vector2(3, 0), at + new Vector2(0, 3), at + new Vector2(-3, 0)], ice with { A = 0.9f });
            DrawPolyline([at + new Vector2(0, -h), at + new Vector2(3, 0), at + new Vector2(0, 3), at + new Vector2(-3, 0), at + new Vector2(0, -h)], new Color("E8FCFF"), 1);
        }
    }
}

/// <summary>Farol de campaña de Ash, de hierro forjado, plantado en el suelo con su luz cálida.</summary>
public partial class LanternNode : Node2D
{
    private float _t;

    public override void _Ready()
    {
        ZIndex = 6;
        AddChild(new PointLight2D { Texture = Fx.Light, Color = new Color("FF9A3A"), Energy = 0.8f, TextureScale = 0.4f });
    }

    public override void _Process(double delta)
    {
        _t += (float)delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        var iron = new Color("2A2024");
        var glow = new Color("FFB04A") with { A = 0.85f + 0.15f * MathF.Sin(_t * 9) };
        DrawLine(new Vector2(0, 2), new Vector2(0, -6), iron, 1);
        DrawRect(new Rect2(-3, -13, 6, 7), iron);
        DrawRect(new Rect2(-2, -12, 4, 5), glow);
        DrawLine(new Vector2(-2, -14), new Vector2(2, -14), iron, 1);
    }
}

/// <summary>Ascua en el suelo: se acerca sola al Portador cuando está cerca y se recoge al tocarla.</summary>
public partial class EmberPickup(Func<Vector2> hero, Action collected) : Node2D
{
    private float _life = 12f;
    private float _t;

    public override void _Ready()
    {
        ZIndex = 4;
        AddChild(new Sprite2D { Texture = Fx.Orb, Modulate = new Color("FFB04A"), Scale = new Vector2(0.5f, 0.5f) });
    }

    public override void _PhysicsProcess(double delta)
    {
        var dt = (float)delta;
        _life -= dt;
        _t += dt;
        Modulate = new Color(1, 1, 1, _life < 2 ? (int)(_t * 10) % 2 : 1);
        if (_life <= 0)
        {
            QueueFree();
            return;
        }
        var target = hero();
        var distance = Position.DistanceTo(target);
        if (distance < 32) Position = Position.MoveToward(target, dt * 120);
        if (distance < 6)
        {
            collected();
            QueueFree();
        }
    }
}
