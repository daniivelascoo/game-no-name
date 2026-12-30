using Godot;
using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Game.Actors;
using LaUltimaLlama.Game.Ui;
using LaUltimaLlama.Game.World;

namespace LaUltimaLlama.Game.Combat;

/// <summary>Texto que sube y se desvanece: daño, combinaciones, avisos.</summary>
public partial class FloatingText(string text, Color color, int size = 8) : Node2D
{
    public override void _Ready()
    {
        ZIndex = 20;
        var label = UiStyle.Label(text, size, color);
        label.LabelSettings.OutlineSize = 3;
        label.Position = new Vector2(-text.Length * size / 2f, -size);
        AddChild(label);
        var tween = CreateTween().SetParallel();
        tween.TweenProperty(this, "position:y", Position.Y - 16, 0.8f).SetEase(Tween.EaseType.Out);
        tween.TweenProperty(this, "modulate:a", 0f, 0.8f).SetDelay(0.3f);
        tween.Chain().TweenCallback(Callable.From(QueueFree));
    }
}

/// <summary>Destello visual de un ataque cuerpo a cuerpo o de área. Solo decoración.</summary>
public partial class SwingFx(AttackShape shape, float range, float angle, Color color) : Node2D
{
    private float _life = 0.18f;

    public override void _Ready()
    {
        ZIndex = 6;
        Rotation = angle;
        if (shape == AttackShape.Arc)
        {
            AddChild(new Sprite2D { Texture = Fx.Slash, Modulate = color, Offset = new Vector2(12, 0), Scale = new Vector2(range / 26f, range / 26f) });
        }
        else if (shape == AttackShape.Cone)
        {
            var particles = new CpuParticles2D
            {
                Texture = Fx.Soft, Amount = 40, Lifetime = 0.35f, OneShot = true, Explosiveness = 0.9f,
                Direction = Vector2.Right, Spread = 30, Gravity = Vector2.Zero,
                InitialVelocityMin = range * 2.2f, InitialVelocityMax = range * 3f, Color = color,
                ScaleAmountMin = 0.6f, ScaleAmountMax = 1.3f, Emitting = true,
            };
            AddChild(particles);
            AddChild(new PointLight2D { Texture = Fx.Light, Color = color, Energy = 1.2f, TextureScale = 0.6f, Position = new Vector2(range / 2, 0) });
            _life = 0.45f;
        }
        else
        {
            _life = 0.3f;
        }
    }

    public override void _Process(double delta)
    {
        _life -= (float)delta;
        Modulate = new Color(1, 1, 1, Math.Clamp(_life * 6, 0, 1));
        if (shape == AttackShape.Nova) QueueRedraw();
        if (_life <= 0) QueueFree();
    }

    public override void _Draw()
    {
        if (shape != AttackShape.Nova) return;
        var progress = 1 - _life / 0.3f;
        DrawArc(Vector2.Zero, range * progress, 0, MathF.Tau, 40, color, 2);
    }
}

/// <summary>Proyectil del jugador. Choca con muros; si atraviesa, sigue tras golpear (Lanza de luz).</summary>
public partial class PlayerProjectile(IArena arena, AttackDefinition attack, Hit hit, Vector2 direction, AttackVisual visual) : Node2D
{
    private readonly HashSet<EnemyNode> _hitAlready = [];
    private float _travelled;

    public override void _Ready()
    {
        ZIndex = 6;
        var color = UiStyle.For(attack.Type);
        AddChild(new Sprite2D { Texture = Fx.Orb, Modulate = color });
        AddChild(new PointLight2D { Texture = Fx.Light, Color = color, Energy = 0.8f, TextureScale = 0.3f });
    }

    public override void _PhysicsProcess(double delta)
    {
        var step = visual.Speed * (float)delta;
        Position += direction * step;
        _travelled += step;

        if (attack.Type == DamageType.Pierce && arena.Room.ExtinguishRuneAt(Position))
        {
            arena.Popup(Loc.T("RUNE_OFF"), Position, UiStyle.Gold);
            Audio.Sfx.Play("runa", -2, 0);
            QueueFree();
            return;
        }
        if (_travelled > visual.Range || arena.Room.BlocksProjectiles(Position))
        {
            QueueFree();
            return;
        }
        foreach (var enemy in arena.Room.Enemies.ToList())
        {
            if (enemy.Model.IsDefeated || _hitAlready.Contains(enemy) || enemy.Position.DistanceTo(Position) > enemy.Radius + 4) continue;
            _hitAlready.Add(enemy);
            arena.StrikeEnemy(enemy, hit, Position - direction * 10);
            if (!visual.PassesThrough)
            {
                QueueFree();
                return;
            }
        }
    }
}

/// <summary>Proyectil enemigo: esporas o descargas rúnicas.</summary>
public partial class EnemyProjectile(IArena arena, Vector2 direction, float speed, int halfHearts, DamageType type) : Node2D
{
    private float _life = 4f;

    public override void _Ready()
    {
        ZIndex = 6;
        var color = UiStyle.For(type);
        AddChild(new Sprite2D { Texture = Fx.Orb, Modulate = color, Scale = new Vector2(0.8f, 0.8f) });
        AddChild(new PointLight2D { Texture = Fx.Light, Color = color, Energy = 0.6f, TextureScale = 0.25f });
    }

    public override void _PhysicsProcess(double delta)
    {
        _life -= (float)delta;
        Position += direction * speed * (float)delta;
        if (_life <= 0 || arena.Room.BlocksProjectiles(Position))
        {
            QueueFree();
            return;
        }
        if (Position.DistanceTo(arena.Hero.Position) < PlayerNode.Radius + 3)
        {
            if (!arena.TryAbsorbProjectile()) arena.HurtPlayer(halfHearts);
            QueueFree();
        }
    }
}

/// <summary>Nube de esporas: daña al jugador mientras está dentro. El Fuego la quema.</summary>
public partial class SporeCloudNode(IArena arena, float radius, float duration, int halfHeartsPerSecond) : Node2D
{
    private float _life = duration;
    private float _tick;

    public float Radius => radius;

    public override void _Ready()
    {
        ZIndex = 5;
        AddChild(new CpuParticles2D
        {
            Texture = Fx.Soft, Amount = (int)(radius * 1.5f), Lifetime = 1.2f, Gravity = new Vector2(0, -6),
            EmissionShape = CpuParticles2D.EmissionShapeEnum.Sphere, EmissionSphereRadius = radius * 0.8f,
            InitialVelocityMin = 2, InitialVelocityMax = 8, Color = new Color(0.62f, 0.85f, 0.42f, 0.7f),
            ScaleAmountMin = 0.8f, ScaleAmountMax = 1.6f, Emitting = true,
        });
    }

    public override void _PhysicsProcess(double delta)
    {
        var dt = (float)delta;
        _life -= dt;
        Modulate = new Color(1, 1, 1, Math.Clamp(_life, 0, 1));
        if (_life <= 0)
        {
            QueueFree();
            return;
        }
        _tick -= dt;
        if (_tick <= 0 && Position.DistanceTo(arena.Hero.Position) < radius)
        {
            _tick = 1f / halfHeartsPerSecond;
            arena.HurtPlayer(1);
        }
    }

    public void Burn()
    {
        _life = Math.Min(_life, 0.25f);
    }
}

/// <summary>Raíces: un círculo de aviso y, tras el retraso, brotan y hacen daño si el jugador sigue dentro.</summary>
public partial class RootSpikesNode(IArena arena, float delay, float radius, int halfHearts) : Node2D
{
    private float _time;
    private bool _struck;

    public override void _Ready() => ZIndex = 1;

    public override void _PhysicsProcess(double delta)
    {
        _time += (float)delta;
        if (!_struck && _time >= delay)
        {
            _struck = true;
            for (var i = 0; i < 5; i++)
            {
                var angle = i * MathF.Tau / 5;
                AddChild(new Sprite2D { Texture = Fx.Roots, Position = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * radius * 0.5f, Offset = new Vector2(0, -6) });
            }
            AddChild(new Sprite2D { Texture = Fx.Roots, Offset = new Vector2(0, -6) });
            if (Position.DistanceTo(arena.Hero.Position) < radius) arena.HurtPlayer(halfHearts);
        }
        if (_time > delay + 0.7f) QueueFree();
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_struck) return;
        var progress = _time / delay;
        DrawCircle(Vector2.Zero, radius, new Color(0.35f, 0.2f, 0.1f, 0.25f + 0.25f * progress));
        DrawArc(Vector2.Zero, radius * progress, 0, MathF.Tau, 32, new Color("E0A84A"), 1);
    }
}
