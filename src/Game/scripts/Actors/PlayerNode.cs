using Godot;
using LaUltimaLlama.Domain.Players;
using LaUltimaLlama.Game.Boot;
using LaUltimaLlama.Game.World;

namespace LaUltimaLlama.Game.Actors;

/// <summary>
/// El Portador en pantalla. Se mueve con WASD o el stick izquierdo y mira hacia donde apunta el ratón
/// (o el stick derecho): ahí salen sus ataques. Anima en cuatro direcciones, deja estela al esquivar,
/// se inclina al atacar y da un respingo al recibir daño.
/// </summary>
public partial class PlayerNode : CharacterBody2D, IModelActor
{
    public const float Speed = 88f, DashSpeed = 240f, DashTime = 0.16f, Radius = 5f;

    private AnimatedSprite2D _sprite = null!;
    private PointLight2D _lantern = null!;
    private float _dashLeft;
    private float _ghostTimer;
    private Vector2 _dashDirection;
    private Vector2 _lastMouse;
    private Tween? _poseTween;

    public Player Model { get; private set; } = null!;

    /// <summary>Dirección de la mira (normalizada). Los ataques salen hacia aquí.</summary>
    public Vector2 Facing { get; private set; } = Vector2.Down;

    /// <summary>True si se está apuntando con mando; la mira se dibuja entonces junto al Portador.</summary>
    public bool AimingWithStick { get; private set; }

    /// <summary>Solo para pruebas automáticas: fija la mira sin ratón.</summary>
    public Vector2? AimOverride { get; set; }

    public bool Frozen { get; set; }

    /// <summary>Punto del suelo bajo el ratón, en píxeles del mundo 2D. Lo calcula la vista HD-2D.</summary>
    public Vector2? AimPoint { get; set; }

    /// <summary>Posición del ratón en la pantalla (480×270), para saber si se ha movido.</summary>
    public Vector2 MouseScreen { get; set; }

    /// <summary>Capa de sprites en pantalla y conversión mundo → pantalla (vista HD-2D), para la estela de la esquiva.</summary>
    public Node2D? ScreenLayer { get; set; }
    public Func<Vector2, Vector2>? ScreenOf { get; set; }

    private string _spriteId = "aegis";
    private bool _deathShown;
    private float _stepTimer;

    public string ModelId => _spriteId;
    public bool Moving => Velocity.Length() > 1;
    public float MoveSpeedRatio => Math.Clamp(Velocity.Length() / Speed, 0.6f, 1.6f);
    public int ActionSerial { get; private set; }
    public string LastAction { get; private set; } = "";
    public bool Flipped => false;

    private void Act(string action)
    {
        LastAction = action;
        ActionSerial++;
    }

    public void Setup(Player model, string spriteId)
    {
        Model = model;
        _spriteId = spriteId;
    }

    /// <summary>Embestida o salto (Embestida estelar, Cometa): avanza de golpe hasta chocar, sin recibir daño.</summary>
    public void Lunge(Vector2 offset)
    {
        MoveAndCollide(offset);
        for (var i = 0; i < 3; i++) SpawnGhost();
    }

    public override void _Ready()
    {
        MotionMode = MotionModeEnum.Floating;
        CollisionLayer = 2;
        CollisionMask = 1;
        AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = Radius }, Position = new Vector2(0, 4) });
        _sprite = new AnimatedSprite2D { SpriteFrames = SpriteSheets.Hero(_spriteId), Animation = "idle_down", Offset = new Vector2(0, -2) };
        AddChild(_sprite);
        _sprite.Play();
        _lantern = new PointLight2D { Texture = Fx.Light, Color = new Color("FFC878"), Energy = 0.7f, TextureScale = 1.4f };
        AddChild(_lantern);
    }

    public override void _PhysicsProcess(double delta)
    {
        var dt = (float)delta;
        Model.Tick(dt);
        UpdateAim();
        if (Frozen || Model.IsDead)
        {
            Velocity = Vector2.Zero;
            Animate();
            return;
        }

        var input = Input.GetVector(InputSetup.Left, InputSetup.Right, InputSetup.Up, InputSetup.Down);
        if (Input.IsActionJustPressed(InputSetup.Dash) && Model.TryDash())
        {
            Audio.Sfx.Play("esquiva", -4);
            _dashLeft = DashTime;
            _dashDirection = input.Length() > 0.2f ? input.Normalized() : Facing;
        }

        if (_dashLeft > 0)
        {
            _dashLeft -= dt;
            Velocity = _dashDirection * DashSpeed;
            _ghostTimer -= dt;
            if (_ghostTimer <= 0)
            {
                _ghostTimer = 0.03f;
                SpawnGhost();
            }
        }
        else
        {
            Velocity = input.Length() > 0.2f ? input.Normalized() * Speed * Math.Min(1f, input.Length()) : Vector2.Zero;
        }
        var before = Position;
        MoveAndSlide();
        _stepTimer -= dt;
        if (Velocity.Length() > 20 && _stepTimer <= 0)
        {
            _stepTimer = 0.3f;
            Audio.Sfx.Play("paso", -16, 0.15f);
        }
        Model.Resource.OnMoved(Position.DistanceTo(before));
        Animate();
        _lantern.Energy = 0.35f + 0.45f * Model.Resource.Ratio;
    }

    private void UpdateAim()
    {
        if (AimOverride is { } forced)
        {
            if (forced.Length() > 0.1f) Facing = forced.Normalized();
            return;
        }
        var stick = Input.GetVector(InputSetup.AimLeft, InputSetup.AimRight, InputSetup.AimUp, InputSetup.AimDown);
        var mouse = MouseScreen;
        if (stick.Length() > 0.35f)
        {
            AimingWithStick = true;
            Facing = stick.Normalized();
        }
        else if (!AimingWithStick || mouse.DistanceTo(_lastMouse) > 2)
        {
            AimingWithStick = false;
            if (AimPoint is { } aim && (aim - GlobalPosition).Length() > 3) Facing = (aim - GlobalPosition).Normalized();
        }
        _lastMouse = mouse;
    }

    private void Animate()
    {
        if (Model.IsDead && !_deathShown)
        {
            _deathShown = true;
            Act("death");
        }
        var dir = MathF.Abs(Facing.X) > MathF.Abs(Facing.Y) * 0.9f ? "side" : Facing.Y > 0 ? "down" : "up";
        var moving = Velocity.Length() > 1;
        var anim = $"{(moving ? "walk" : "idle")}_{dir}";
        if (_sprite.Animation != anim) _sprite.Play(anim);
        _sprite.SpeedScale = moving ? Math.Clamp(Velocity.Length() / Speed, 0.6f, 1.6f) : 1f;
        _sprite.FlipH = dir == "side" && Facing.X < 0;
        _sprite.Modulate = Model.IsInvulnerable && _dashLeft <= 0
            ? new Color(1, 1, 1, (int)(Time.GetTicksMsec() / 70) % 2 == 0 ? 0.35f : 1f)
            : Colors.White;
    }

    /// <summary>Se inclina hacia la mira al atacar.</summary>
    public void PlayAttack(bool cast = false)
    {
        Act(cast ? "cast" : "attack");
        _poseTween?.Kill();
        _sprite.Position = Vector2.Zero;
        _sprite.Scale = Vector2.One;
        _poseTween = CreateTween();
        _poseTween.TweenProperty(_sprite, "position", Facing * 3, 0.05f);
        _poseTween.Parallel().TweenProperty(_sprite, "scale", new Vector2(1.1f, 0.92f), 0.05f);
        _poseTween.TweenProperty(_sprite, "position", Vector2.Zero, 0.12f).SetEase(Tween.EaseType.Out);
        _poseTween.Parallel().TweenProperty(_sprite, "scale", Vector2.One, 0.12f);
    }

    /// <summary>Respingo al recibir daño.</summary>
    public void PlayHurt()
    {
        Act("hurt");
        _poseTween?.Kill();
        _poseTween = CreateTween();
        _sprite.Scale = new Vector2(0.8f, 1.2f);
        _sprite.SelfModulate = new Color(1.6f, 0.5f, 0.5f);
        _poseTween.TweenProperty(_sprite, "scale", Vector2.One, 0.2f).SetTrans(Tween.TransitionType.Back);
        _poseTween.Parallel().TweenProperty(_sprite, "self_modulate", Colors.White, 0.25f);
    }

    private void SpawnGhost()
    {
        var texture = _sprite.SpriteFrames.GetFrameTexture(_sprite.Animation, _sprite.Frame);
        var ghost = new Sprite2D
        {
            Texture = texture, Offset = _sprite.Offset, FlipH = _sprite.FlipH,
            Modulate = new Color(0.6f, 0.8f, 1f, 0.5f), ZIndex = -1,
        };
        if (ScreenLayer is not null && ScreenOf is not null)
        {
            ghost.Position = ScreenOf(GlobalPosition).Round();
            ScreenLayer.AddChild(ghost);
        }
        else
        {
            ghost.GlobalPosition = GlobalPosition;
            GetParent().AddChild(ghost);
        }
        var tween = ghost.CreateTween();
        tween.TweenProperty(ghost, "modulate:a", 0f, 0.2f);
        tween.TweenCallback(Callable.From(ghost.QueueFree));
    }
}
