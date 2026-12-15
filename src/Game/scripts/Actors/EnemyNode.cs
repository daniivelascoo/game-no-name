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
public partial class EnemyNode : CharacterBody2D
{
    private static readonly Dictionary<string, string> Sprites = new()
    {
        ["Brotín"] = "brotin", ["Seta Agria"] = "seta_agria", ["Rey Moho"] = "rey_moho",
        ["Escarabajo Verde"] = "escarabajo_verde", ["Escarabajo Cornudo"] = "escarabajo_cornudo",
        ["Escarabajo Rúnico"] = "escarabajo_runico", ["El Guardián Musgoso"] = "guardian",
    };

    private IArena _arena = null!;
    private Sprite2D _sprite = null!;
    private Label _warning = null!;
    private float _flash;
    private bool _hitWall;
    private float _t;

    public Enemy Model { get; private set; } = null!;
    public IEnemyBrain Brain { get; private set; } = null!;
    public int FormIndex { get; private set; }
    public bool IsBoss { get; private set; }
    public float Radius { get; private set; }
    public EnemyNode? Summoner { get; set; }
    public string Pose { get; private set; } = "quieto";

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
        var texture = Fx.Sprite(Sprites.GetValueOrDefault(Model.Name, "brotin"));
        Radius = IsBoss ? 14 : Math.Max(5, texture.GetWidth() / 2f - 3);
        AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = Radius }, Position = new Vector2(0, IsBoss ? 6 : 2) });
        _sprite = new Sprite2D { Texture = texture, Offset = new Vector2(0, -texture.GetHeight() / 2f + Radius) };
        AddChild(_sprite);
        _warning = UiStyle.Label("!", 8, UiStyle.Danger);
        _warning.Position = new Vector2(-4, -texture.GetHeight() + Radius - 18);
        _warning.Visible = false;
        AddChild(_warning);
        if (!IsBoss) AddChild(new LevelBadge(Model.Level, FormIndex) { Position = new Vector2(0, -texture.GetHeight() + Radius - 6) });
        if (IsBoss) AddChild(new PointLight2D { Texture = Fx.Light, Color = new Color("D8FF60"), Energy = 0.6f, TextureScale = 0.8f });
    }

    public void Flash() => _flash = 0.12f;

    public override void _PhysicsProcess(double delta)
    {
        var dt = (float)delta;
        _t += dt;
        Model.Tick(dt);
        if (Model.IsDefeated) return;

        var hero = _arena.Hero;
        var minions = _arena.Room.Enemies.Count(e => e.Summoner == this && !e.Model.IsDefeated);
        var perception = new Perception(
            new Vec2(Position.X, Position.Y), new Vec2(hero.Position.X, hero.Position.Y), dt,
            _arena.Room.IsOnLiveMoss(Position), _hitWall, minions, _arena.Room.RunesLit);
        var intent = Brain.Think(Model, perception);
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
        _sprite.FlipV = Pose is "volteado" or "volteada";
        _sprite.Rotation = Pose == "aturdido" ? MathF.Sin(_t * 18) * 0.15f : 0;
        _warning.Visible = Pose == "aviso";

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

    public override void _Draw()
    {
        if (IsBoss || Model.Health >= Model.MaxHealth) return;
        var width = 18f;
        var y = Radius + 6;
        DrawRect(new Rect2(-width / 2 - 1, y - 1, width + 2, 4), new Color(0.04f, 0.03f, 0.06f));
        DrawRect(new Rect2(-width / 2, y, width * Model.Health / Model.MaxHealth, 2), new Color("E0303C"));
        if (Model.Guard.Max > 0)
            DrawRect(new Rect2(-width / 2, y + 2, width * Model.Guard.Current / Model.Guard.Max, 1), new Color("E0A84A"));
    }
}

/// <summary>Etiqueta «Nv 12» sobre el enemigo. Su color avisa de la forma: gris, dorada o roja.</summary>
public partial class LevelBadge(int level, int formIndex) : Node2D
{
    public override void _Ready()
    {
        ZIndex = 5;
        var (fill, border, text) = UiStyle.Tier(formIndex);
        var label = UiStyle.Label($"Nv{level}", 8, text);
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
