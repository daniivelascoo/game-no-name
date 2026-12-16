using Godot;
using Environment = Godot.Environment;
using LaUltimaLlama.Domain.Rooms;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Game.Actors;
using LaUltimaLlama.Game.Ui;

namespace LaUltimaLlama.Game.World;

/// <summary>
/// Presentación HD-2D (GDD §14, D-029 a D-032). La lógica del juego sigue en 2D, en la vista <see cref="Play"/>
/// (salas, colisiones, IA y efectos, en píxeles). Esta clase la enseña así:
/// <list type="number">
/// <item>Escenario 3D construido a partir de la sala y renderizado a 480×270 con el filtro de pixel art.</item>
/// <item>Los efectos 2D de <see cref="Play"/> proyectados sobre el suelo 3D, sin filtro.</item>
/// <item>Los sprites de los actores, nítidos y en su posición proyectada, por encima de todo lo anterior.</item>
/// </list>
/// Escala: 1 casilla (16 px) = 1 unidad 3D. La cámara está a la distancia a la que 1 unidad mide unos 16 px.
/// </summary>
public partial class Hd2dView : Node
{
    public const float TilePx = 16f;
    private const int SceneLayer = 1, OverlayLayer = 2;
    private static readonly Vector3 CameraOffset = new(0, 23.2f, 15.0f);

    private SubViewport _scene = null!, _overlay = null!;
    private Camera3D _cam = null!, _overlayCam = null!;
    private Node3D _roomRoot = null!, _dynamic = null!;
    private MeshInstance3D _ground = null!;
    private OmniLight3D _lantern = null!;
    private MeshInstance3D _aimRing = null!;
    private Node2D _sprites = null!;
    private CanvasLayer _sceneLayer = null!, _spriteLayer = null!;
    private readonly List<(Node2D Actor, Node2D Anchor)> _tracked = [];
    private RoomView? _room;
    private int _roomVersion = -1;
    private Vector3 _target;
    private float _shake;
    private readonly Random _shakeRandom = new(7);

    /// <summary>Mundo 2D del juego (no se ve directamente).</summary>
    public SubViewport Play { get; private set; } = null!;

    public PlayerNode? Hero { get; set; }

    public override void _Ready()
    {
        Play = new SubViewport
        {
            Name = "Juego2D", Disable3D = true, TransparentBg = true, Size = new Vector2I(64, 64),
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always, CanvasItemDefaultTextureFilter = Viewport.DefaultCanvasItemTextureFilter.Nearest,
        };
        AddChild(Play);

        // Las dos vistas 3D comparten un mundo: la escena (filtrada) y los efectos del suelo (sin filtro).
        var world = new World3D();
        _scene = new SubViewport { Name = "Escena3D", Size = new Vector2I(Screen.Width, Screen.Height), RenderTargetUpdateMode = SubViewport.UpdateMode.Always, World3D = world };
        AddChild(_scene);
        _overlay = new SubViewport { Name = "Efectos3D", Size = _scene.Size, TransparentBg = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Always, World3D = world };
        AddChild(_overlay);

        _cam = new Camera3D { Fov = 34, CullMask = SceneLayer, Environment = SceneEnvironment(), Current = true };
        _scene.AddChild(_cam);
        _overlayCam = new Camera3D { Fov = 34, CullMask = OverlayLayer, Environment = new Environment { BackgroundMode = Environment.BGMode.ClearColor }, Current = true };
        _overlay.AddChild(_overlayCam);

        var moon = new DirectionalLight3D { LightColor = new Color("9DB8FF"), LightEnergy = 0.8f, ShadowEnabled = true, Layers = SceneLayer };
        moon.RotationDegrees = new Vector3(-58, -30, 0);
        _scene.AddChild(moon);
        _lantern = new OmniLight3D { LightColor = new Color("FFB45A"), OmniRange = 8, OmniAttenuation = 1.2f, LightEnergy = 2f, ShadowEnabled = false };
        _scene.AddChild(_lantern);

        _roomRoot = new Node3D { Name = "Sala3D" };
        _scene.AddChild(_roomRoot);
        _aimRing = new MeshInstance3D
        {
            Name = "Mira", Layers = OverlayLayer, Visible = false,
            Mesh = new TorusMesh { InnerRadius = 0.32f, OuterRadius = 0.42f, Rings = 24, RingSegments = 4 },
            MaterialOverride = new StandardMaterial3D { ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, AlbedoColor = new Color("FFD36A") },
        };
        _scene.AddChild(_aimRing);

        _sceneLayer = new CanvasLayer { Layer = 0, Name = "CapaEscena" };
        AddChild(_sceneLayer);
        var shader = GD.Load<Shader>("res://shaders/pixel_art.gdshader");
        _sceneLayer.AddChild(new TextureRect
        {
            Texture = _scene.GetTexture(), Size = Screen.Size, TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            Material = new ShaderMaterial { Shader = shader }, MouseFilter = Control.MouseFilterEnum.Ignore,
        });
        _sceneLayer.AddChild(new TextureRect
        {
            Texture = _overlay.GetTexture(), Size = Screen.Size, TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        });

        _spriteLayer = new CanvasLayer { Layer = 1, Name = "CapaSprites" };
        AddChild(_spriteLayer);
        _sprites = new Node2D { Name = "Sprites", YSortEnabled = true, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
        _spriteLayer.AddChild(_sprites);
    }

    private static Environment SceneEnvironment() => new()
    {
        BackgroundMode = Environment.BGMode.Color, BackgroundColor = new Color("040A08"),
        AmbientLightSource = Environment.AmbientSource.Color, AmbientLightColor = new Color("4A6A90"), AmbientLightEnergy = 0.7f,
        FogEnabled = true, FogLightColor = new Color("06100C"), FogDensity = 0.012f,
        GlowEnabled = true, GlowIntensity = 0.6f, GlowBloom = 0.05f, TonemapMode = Environment.ToneMapper.Aces,
    };

    // ---------------------------------------------------------------- coordenadas

    /// <summary>Píxeles del mundo 2D → posición en el suelo 3D.</summary>
    public static Vector3 ToWorld(Vector2 px, float y = 0) => new(px.X / TilePx, y, px.Y / TilePx);

    /// <summary>Píxeles del mundo 2D → píxeles de pantalla (480×270).</summary>
    public Vector2 ToScreen(Vector2 px) => _cam.UnprojectPosition(ToWorld(px));

    /// <summary>Píxeles de pantalla → punto del suelo en píxeles del mundo 2D (para apuntar con el ratón).</summary>
    public Vector2? ToPlay(Vector2 screen)
    {
        var origin = _cam.ProjectRayOrigin(screen);
        var dir = _cam.ProjectRayNormal(screen);
        if (Mathf.Abs(dir.Y) < 1e-4f) return null;
        var t = -origin.Y / dir.Y;
        var hit = origin + dir * t;
        return new Vector2(hit.X * TilePx, hit.Z * TilePx);
    }

    public void Shake(float amount) => _shake = Mathf.Max(_shake, amount);

    /// <summary>Mira en el suelo (GDD §10): anillo bajo el puntero, o null para ocultarla.</summary>
    public void SetAim(Vector2? playPosition)
    {
        _aimRing.Visible = playPosition is not null;
        if (playPosition is not { } p) return;
        _aimRing.Position = ToWorld(p, 0.05f);
        var pulse = 1 + 0.08f * Mathf.Sin((float)Time.GetTicksMsec() / 160f);
        _aimRing.Scale = new Vector3(pulse, 1, pulse);
    }

    // ---------------------------------------------------------------- actores

    /// <summary>
    /// Lleva los dibujos de un actor (sprite, barras, avisos) a la capa de sprites, donde se pintan nítidos en su
    /// posición proyectada. El cuerpo, la colisión y la lógica se quedan en el mundo 2D.
    /// </summary>
    public void Track(Node2D actor)
    {
        var anchor = new Node2D { Name = $"Sprite_{actor.Name}" };
        _sprites.AddChild(anchor);
        foreach (var child in actor.GetChildren().OfType<CanvasItem>().ToList())
        {
            if (child is CollisionShape2D or Light2D) { (child as Light2D)?.Hide(); continue; }
            actor.RemoveChild(child);
            anchor.AddChild(child);
        }
        if (actor is PlayerNode hero)
        {
            hero.ScreenLayer = _sprites;
            hero.ScreenOf = ToScreen;
        }
        _tracked.Add((actor, anchor));
        UpdateAnchor(actor, anchor);
    }

    private void UpdateAnchor(Node2D actor, Node2D anchor)
    {
        anchor.Visible = actor.IsInsideTree() && actor.Visible;
        if (!anchor.Visible) return;
        var screen = ToScreen(actor.GlobalPosition);
        anchor.Position = screen.Round();
        anchor.Modulate = actor.Modulate;
    }

    // ---------------------------------------------------------------- sala

    /// <summary>Construye la sala en 3D y ajusta la vista 2D del juego a su tamaño.</summary>
    public void ShowRoom(RoomView room)
    {
        _room = room;
        var b = room.Bounds;
        Play.Size = new Vector2I((int)b.Size.X, (int)b.Size.Y);
        Play.CanvasTransform = new Transform2D(0, -b.Position);

        foreach (var child in _roomRoot.GetChildren()) child.QueueFree();
        RoomMeshes.Build(_roomRoot, room, SceneLayer);
        _dynamic = new Node3D { Name = "Dinamico" };
        _roomRoot.AddChild(_dynamic);
        _roomVersion = -1;

        _ground = new MeshInstance3D
        {
            Name = "EfectosEnElSuelo", Layers = OverlayLayer,
            Mesh = new PlaneMesh { Size = new Vector2(b.Size.X, b.Size.Y) / TilePx },
            MaterialOverride = new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                AlbedoTexture = Play.GetTexture(), TextureFilter = BaseMaterial3D.TextureFilterEnum.Nearest,
                CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            },
            Position = ToWorld(b.GetCenter(), 0.03f),
        };
        _roomRoot.AddChild(_ground);

        if (Hero is not null) _target = ToWorld(Hero.GlobalPosition);
        PlaceCamera(1);
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        for (var i = _tracked.Count - 1; i >= 0; i--)
        {
            var (actor, anchor) = _tracked[i];
            if (!IsInstanceValid(actor) || actor.IsQueuedForDeletion())
            {
                anchor.QueueFree();
                _tracked.RemoveAt(i);
                continue;
            }
            UpdateAnchor(actor, anchor);
        }

        if (_room is not null && IsInstanceValid(_room) && _room.Version != _roomVersion)
        {
            _roomVersion = _room.Version;
            foreach (var child in _dynamic.GetChildren()) child.QueueFree();
            RoomMeshes.BuildDynamic(_dynamic, _room, SceneLayer);
        }

        if (Hero is not null && IsInstanceValid(Hero) && Hero.IsInsideTree())
        {
            _target = _target.Lerp(ToWorld(Hero.GlobalPosition), 1 - Mathf.Exp(-dt * 8));
            var ratio = 0.6f + 0.4f * Hero.Model.Resource.Ratio;
            _lantern.Position = ToWorld(Hero.GlobalPosition, 1.8f);
            _lantern.LightEnergy = 0.8f + 1.8f * ratio;
            var mouse = GetViewport().GetMousePosition();
            Hero.MouseScreen = mouse;
            Hero.AimPoint = ToPlay(mouse);
        }
        PlaceCamera(dt);
    }


    private void PlaceCamera(float dt)
    {
        _shake = Mathf.Max(0, _shake - dt * 3);
        var jitter = _shake > 0 ? new Vector3((float)_shakeRandom.NextDouble() - 0.5f, 0, (float)_shakeRandom.NextDouble() - 0.5f) * _shake * 0.4f : Vector3.Zero;
        var look = _target + jitter;
        _cam.Position = look + CameraOffset;
        _cam.LookAt(look);
        _overlayCam.Transform = _cam.Transform;
    }
}
