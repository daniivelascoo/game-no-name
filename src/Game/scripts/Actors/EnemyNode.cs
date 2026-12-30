using Godot;
using LaUltimaLlama.Domain.Ai;
using LaUltimaLlama.Domain.Enemies;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Game.Ui;
using LaUltimaLlama.Game.World;

namespace LaUltimaLlama.Game.Actors;

/// <summary>
/// Un enemigo en pantalla. El comportamiento del dominio decide; este nodo se mueve, choca, hace daño por contacto
/// y se dibuja con su etiqueta de nivel, su barra de vida y el color de sus estados.
/// </summary>
public partial class EnemyNode : CharacterBody2D, IModelActor
{
    /// <summary>Hoja de la forma en art/enemies: ENEMY_FATUO_2 → fatuo_2 (tools/art/enemigos.py).</summary>
    private static string SpriteOf(string formKey) =>
        formKey.StartsWith("ENEMY_") ? formKey["ENEMY_".Length..].ToLowerInvariant() : "fatuo_1";

    private IArena _arena = null!;
    private AnimatedSprite2D _sprite = null!;
    private Label _warning = null!;
    private Node2D _stars = null!;
    private Color _bodyColor = Colors.White;
    private bool _dying;
    private float _flash;
    private bool _hitWall;
    private float _t;

    public Enemy Model { get; private set; } = null!;

    /// <summary>Lo arrastra una fuerza (Colapso de Hollow) hasta chocar con algo.</summary>
    public void Pull(Vector2 offset) => MoveAndCollide(offset);
    public IEnemyBrain Brain { get; private set; } = null!;
    public int FormIndex { get; private set; }
    public bool IsBoss { get; private set; }
    public float Radius { get; private set; }
    public EnemyNode? Summoner { get; set; }
    public string Pose { get; private set; } = "quieto";

    public string ModelId => SpriteOf(Model.Name);
    public Vector2 Facing => new(Brain.Facing.X, Brain.Facing.Y);
    public bool Moving => Velocity.Length() > 4 && !Flipped && !Model.IsStunned;
    public float MoveSpeedRatio => Math.Clamp(Velocity.Length() / 40f, 0.7f, 2.5f);
    public int ActionSerial { get; private set; }
    public string LastAction { get; private set; } = "";
    public bool Flipped => Pose is "volteado" or "volteada";

    private void Act(string action)
    {
        LastAction = action;
        ActionSerial++;
    }

    public void Setup(IArena arena, Enemy model, IEnemyBrain brain, int formIndex, bool isBoss)
    {
        _arena = arena;
        Model = model;
        Brain = brain;
        FormIndex = formIndex;
        IsBoss = isBoss;
    }

    public override void _Ready()
    {
        MotionMode = MotionModeEnum.Floating;
        CollisionLayer = 4;
        CollisionMask = 1;
        var frames = SpriteSheets.Enemy(SpriteOf(Model.Name));
        var texture = frames.GetFrameTexture("idle", 0);
        Radius = IsBoss ? 18 : Math.Max(5, texture.GetWidth() / 2f - 3);
        AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = Radius }, Position = new Vector2(0, IsBoss ? 6 : 2) });
        // El sprite se ancla por los pies para que aplastarse y estirarse no lo despegue del suelo.
        _sprite = new AnimatedSprite2D
        {
            SpriteFrames = frames, Animation = "idle", Centered = false,
            Offset = new Vector2(-texture.GetWidth() / 2f, -texture.GetHeight()),
            Position = new Vector2(0, Radius),
        };
        _sprite.Play();
        _sprite.Frame = (int)(GD.Randi() % 2);
        AddChild(_sprite);
        _bodyColor = BodyColor(texture);
        _stars = new StunStars { Position = new Vector2(0, -texture.GetHeight() + Radius - 2), Visible = false };
        AddChild(_stars);
        _warning = UiStyle.Label("!", 8, UiStyle.Danger);
        _warning.Position = new Vector2(-4, -texture.GetHeight() + Radius - 18);
        _warning.Visible = false;
        AddChild(_warning);
        AddChild(new EnemyBars(this));
        if (!IsBoss) AddChild(new LevelBadge(Model.Level, FormIndex) { Position = new Vector2(0, -texture.GetHeight() + Radius - 6) });
        if (IsBoss) AddChild(new PointLight2D { Texture = Fx.Light, Color = new Color("C8A0FF"), Energy = 0.6f, TextureScale = 0.8f });
    }

    public void Flash()
    {
        Act("hurt");
        _flash = 0.12f;
        _sprite.Scale = new Vector2(1.25f, 0.8f);
    }

    /// <summary>Muere: salta, estalla en partículas de su color y desaparece.</summary>
    public void PlayDeath()
    {
        _dying = true;
        Act("death");
        _warning.Visible = false;
        _stars.Visible = false;
        var burst = new CpuParticles2D
        {
            Emitting = true, OneShot = true, Explosiveness = 1, Amount = IsBoss ? 60 : 18,
            Lifetime = 0.6, Direction = Vector2.Up, Spread = 180, InitialVelocityMin = 30, InitialVelocityMax = 80,
            Gravity = new Vector2(0, 160), ScaleAmountMin = 1, ScaleAmountMax = 2, Color = _bodyColor,
            Position = GlobalPosition + new Vector2(0, -4),
        };
        GetParent().AddChild(burst);
        GetTree().CreateTimer(1.0).Timeout += burst.QueueFree;
        var tween = CreateTween();
        tween.TweenProperty(_sprite, "scale", new Vector2(0.7f, 1.4f), 0.08f);
        tween.TweenProperty(_sprite, "scale", new Vector2(1.6f, 0.1f), 0.12f);
        tween.Parallel().TweenProperty(this, "modulate:a", 0f, 0.15f);
        tween.TweenCallback(Callable.From(QueueFree));
    }

    private static Color BodyColor(Texture2D texture)
    {
        var image = texture.GetImage();
        var counts = new Dictionary<Color, int>();
        for (var y = 0; y < image.GetHeight(); y++)
        for (var x = 0; x < image.GetWidth(); x++)
        {
            var c = image.GetPixel(x, y);
            if (c.A < 0.5f || c.V < 0.25f) continue;
            counts[c] = counts.GetValueOrDefault(c) + 1;
        }
        return counts.Count == 0 ? Colors.White : counts.MaxBy(kv => kv.Value).Key;
    }

    public override void _PhysicsProcess(double delta)
    {
        var dt = (float)delta;
        _t += dt;
        Model.Tick(dt);
        if (Model.IsDefeated || _dying) return;

        var hero = _arena.Hero;
        var minions = _arena.Room.Enemies.Count(e => e.Summoner == this && !e.Model.IsDefeated);
        var perception = new Perception(
            new Vec2(Position.X, Position.Y), new Vec2(hero.Position.X, hero.Position.Y), dt,
            _arena.Room.IsOnLiveMoss(Position), _hitWall, minions, _arena.Room.RunesLit);
        var intent = Brain.Think(Model, perception);
        if (intent.Pose != Pose && intent.Pose is "embestir" or "lanzar" or "conjurar")
            Act(intent.Pose == "conjurar" ? "cast" : "attack");
        Pose = intent.Pose;

        Velocity = new Vector2(intent.Velocity.X, intent.Velocity.Y);
        MoveAndSlide();
        _hitWall = GetSlideCollisionCount() > 0 && intent.Velocity.Length > 100;

        foreach (var action in intent.Actions) _arena.Execute(action, this);
        if (intent.ContactHalfHearts > 0 && Position.DistanceTo(hero.Position) < Radius + PlayerNode.Radius + 2)
            _arena.HurtPlayer(intent.ContactHalfHearts);

        Animate(dt);
    }

    private void Animate(float dt)
    {
        if (MathF.Abs(Brain.Facing.X) > 0.2f) _sprite.FlipH = Brain.Facing.X < 0;
        var flipped = Pose is "volteado" or "volteada";
        var stunned = Pose == "aturdido" || Model.IsStunned;
        var warning = Pose == "aviso";
        var moving = Velocity.Length() > 4 && !stunned && !flipped;

        var anim = moving ? "walk" : "idle";
        if (_sprite.Animation != anim) _sprite.Play(anim);
        _sprite.SpeedScale = moving ? Math.Clamp(Velocity.Length() / 40f, 0.7f, 2.5f) : stunned || flipped ? 0 : 1;
        _sprite.FlipV = flipped;
        _sprite.Rotation = stunned ? MathF.Sin(_t * 18) * 0.12f : flipped ? MathF.Sin(_t * 30) * 0.08f : 0;
        // Aviso: se hincha y tiembla antes de golpear. Así el jugador puede leerlo y esquivar.
        _sprite.Scale = warning
            ? new Vector2(1.12f + 0.04f * MathF.Sin(_t * 40), 0.9f)
            : _sprite.Scale.Lerp(Vector2.One, Math.Min(1, dt * 14));
        _warning.Visible = warning;
        _warning.Modulate = new Color(1, 1, 1, 0.6f + 0.4f * MathF.Sin(_t * 25));
        _stars.Visible = stunned;

        var s = Model.Statuses;
        var tint = s.Has(StatusEffect.Frozen) ? new Color("A8E8FF")
            : s.Has(StatusEffect.Poisoned) ? new Color("B8F090")
            : s.Has(StatusEffect.Wet) ? new Color("B0C8FF")
            : s.Has(StatusEffect.Exposed) ? new Color(1f, 1f, 0.75f + 0.25f * MathF.Sin(_t * 12))
            : Colors.White;
        if (_flash > 0)
        {
            _flash -= dt;
            tint = new Color(3, 3, 3);
        }
        _sprite.Modulate = tint;
        QueueRedraw();
    }

    /// <summary>Barras de vida y de guardia, bajo el enemigo.</summary>
    internal void DrawBars(CanvasItem canvas)
    {
        if (IsBoss || Model.Health >= Model.MaxHealth) return;
        var width = 18f;
        var y = Radius + 6;
        canvas.DrawRect(new Rect2(-width / 2 - 1, y - 1, width + 2, 4), new Color(0.04f, 0.03f, 0.06f));
        canvas.DrawRect(new Rect2(-width / 2, y, width * Model.Health / Model.MaxHealth, 2), new Color("E0303C"));
        if (Model.Guard.Max > 0)
            canvas.DrawRect(new Rect2(-width / 2, y + 2, width * Model.Guard.Current / Model.Guard.Max, 1), new Color("E0A84A"));
    }
}

/// <summary>Dibuja las barras de su enemigo; es un nodo aparte para poder llevarlo a la capa de sprites (HD-2D).</summary>
public partial class EnemyBars(EnemyNode owner) : Node2D
{
    public override void _Process(double delta) => QueueRedraw();

    public override void _Draw() => owner.DrawBars(this);
}

/// <summary>Estrellitas que giran sobre la cabeza de un enemigo aturdido.</summary>
public partial class StunStars : Node2D
{
    private float _t;

    public override void _Process(double delta)
    {
        _t += (float)delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        for (var i = 0; i < 3; i++)
        {
            var a = _t * 5 + i * MathF.Tau / 3;
            var p = new Vector2(MathF.Cos(a) * 7, MathF.Sin(a) * 2.5f);
            var c = MathF.Sin(a) > 0 ? new Color("FFE45C") : new Color("B89A30");
            DrawRect(new Rect2(p.X - 1, p.Y, 3, 1), c);
            DrawRect(new Rect2(p.X, p.Y - 1, 1, 3), c);
        }
    }
}

/// <summary>Etiqueta «Nv 12» sobre el enemigo. Su color avisa de la forma: gris, dorada o roja.</summary>
public partial class LevelBadge(int level, int formIndex) : Node2D
{
    public override void _Ready()
    {
        ZIndex = 5;
        var (fill, border, text) = UiStyle.Tier(formIndex);
        var label = UiStyle.Label(Loc.T("LEVEL_SHORT", level), 8, text);
        label.LabelSettings.OutlineSize = 0;
        var width = 8 * label.Text.Length + 4;
        AddChild(new Panel
        {
            Position = new Vector2(-width / 2f, -6),
            Size = new Vector2(width, 11),
            Theme = null,
        });
        var panel = GetChild<Panel>(0);
        var style = new StyleBoxFlat
        {
            BgColor = fill, BorderColor = border,
            BorderWidthLeft = 1, BorderWidthRight = 1, BorderWidthTop = 1, BorderWidthBottom = 1,
        };
        panel.AddThemeStyleboxOverride("panel", style);
        label.Position = new Vector2(-width / 2f + 2, -5);
        AddChild(label);
    }
}
