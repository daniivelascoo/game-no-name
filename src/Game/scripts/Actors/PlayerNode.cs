using Godot;
using LaUltimaLlama.Domain.Players;
using LaUltimaLlama.Game.Boot;
using LaUltimaLlama.Game.World;

namespace LaUltimaLlama.Game.Actors;

/// <summary>Tilo en pantalla: movimiento, esquiva, farol y parpadeo al recibir daño.</summary>
public partial class PlayerNode : CharacterBody2D
{
    public const float Speed = 88f, DashSpeed = 240f, DashTime = 0.16f, Radius = 5f;

    private Sprite2D _sprite = null!;
    private PointLight2D _lantern = null!;
    private float _dashLeft;
    private Vector2 _dashDirection;
    private float _walk;

    public Player Model { get; private set; } = null!;
    public Vector2 Facing { get; private set; } = Vector2.Down;
    public bool Frozen { get; set; }

    public void Setup(Player model) => Model = model;

    public override void _Ready()
    {
        MotionMode = MotionModeEnum.Floating;
        CollisionLayer = 2;
        CollisionMask = 1;
        AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = Radius }, Position = new Vector2(0, 4) });
        _sprite = new Sprite2D { Texture = Fx.Sprite("tilo"), Offset = new Vector2(0, -2) };
        AddChild(_sprite);
        _lantern = new PointLight2D { Texture = Fx.Light, Color = new Color("FFC878"), Energy = 0.7f, TextureScale = 1.4f, ShadowEnabled = false };
        AddChild(_lantern);
    }

    public override void _PhysicsProcess(double delta)
    {
        var dt = (float)delta;
        Model.Tick(dt);
        if (Frozen || Model.IsDead)
        {
            Velocity = Vector2.Zero;
            return;
        }

        var input = Input.GetVector(InputSetup.Left, InputSetup.Right, InputSetup.Up, InputSetup.Down);
        if (input.Length() > 0.2f) Facing = input.Normalized();

        if (Input.IsActionJustPressed(InputSetup.Dash) && Model.TryDash())
        {
            _dashLeft = DashTime;
            _dashDirection = input.Length() > 0.2f ? input.Normalized() : Facing;
        }

        if (_dashLeft > 0)
        {
            _dashLeft -= dt;
            Velocity = _dashDirection * DashSpeed;
        }
        else
        {
            Velocity = input.Length() > 0.2f ? input.Normalized() * Speed * Math.Min(1f, input.Length()) : Vector2.Zero;
        }
        MoveAndSlide();

        _walk += Velocity.Length() > 1 ? dt * 10 : 0;
        _sprite.Position = new Vector2(0, Velocity.Length() > 1 ? -MathF.Abs(MathF.Sin(_walk)) : 0);
        if (MathF.Abs(Facing.X) > 0.3f) _sprite.FlipH = Facing.X < 0;
        _sprite.Modulate = Model.IsInvulnerable && _dashLeft <= 0
            ? new Color(1, 1, 1, (int)(Time.GetTicksMsec() / 70) % 2 == 0 ? 0.35f : 1f)
            : Colors.White;
        _lantern.Energy = 0.35f + 0.45f * (Model.Light / Model.MaxLight);
    }
}
