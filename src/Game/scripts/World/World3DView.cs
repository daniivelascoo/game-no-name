using Godot;
using Environment = Godot.Environment;
using LaUltimaLlama.Game.Actors;
using LaUltimaLlama.Game.Ui;
using LaUltimaLlama.Game.Render3D;

namespace LaUltimaLlama.Game.World;

/// <summary>
/// Presentación en 3D realista (GDD §14, D-046). La lógica sigue en 2D, en la vista <see cref="Play"/> (salas,
/// colisiones, IA y efectos, en píxeles). Esta clase la enseña así:
/// <list type="number">
/// <item>Escenario 3D de la sala con mallas, texturas PBR y desgaste procedural (<see cref="RoomMeshes"/>).</item>
/// <item>Cada actor con su modelo 3D con esqueleto y animaciones (<see cref="ActorModel"/>), que lo sigue.</item>
/// <item>Luz de luna direccional con sombras, reflejos especulares (SSR y sonda) y planares (agua), bloom de lo
/// emisivo, niebla volumétrica y gradación de color (<see cref="ColorGrade"/>).</item>
/// <item>Los efectos 2D de <see cref="Play"/> proyectados sobre el suelo, y las barras y avisos en pantalla.</item>
/// </list>
/// Escala: 1 casilla (16 px) = 1 unidad 3D. La escena se pinta a la resolución real de la ventana.
/// </summary>
public partial class World3DView : Node
{
    public const float TilePx = 16f;
    private const uint SceneLayer = 1, OverlayLayer = 2;

    /// <summary>Los modelos se ven algo más grandes que su colisión para leerse bien desde la cámara alta.</summary>
    private const float ActorScale = 1.5f;
    private static readonly Vector3 CameraOffset = new(0, 21.5f, 14.0f);

    private SubViewport _scene = null!, _overlay = null!;
    private Camera3D _cam = null!, _overlayCam = null!;
    private Node3D _roomRoot = null!, _dynamic = null!, _actors = null!;
    private OmniLight3D _lantern = null!;
    private MeshInstance3D _aimRing = null!;
    private Node2D _sprites = null!;
    private World3D _world = null!;
    private PlanarReflection? _reflection;
    private readonly List<Tracked> _tracked = [];
    private RoomView? _room;
    private int _roomVersion = -1;
    private Vector3 _target;
    private float _shake;
    private readonly Random _shakeRandom = new(7);

    private sealed class Tracked
    {
        public required Node2D Actor;
        public required Node2D Anchor;
        public ActorModel? Model;
        public int Serial;
    }

    /// <summary>Mundo 2D del juego (no se ve directamente).</summary>
    public SubViewport Play { get; private set; } = null!;

    public PlayerNode? Hero { get; set; }

    /// <summary>Distancia de la cámara (1 = la del juego). Solo se cambia en pruebas y capturas.</summary>
    public float Zoom { get; set; } = 1f;

    public override void _Ready()
    {
        Play = new SubViewport
        {
            Name = "Juego2D", Disable3D = true, TransparentBg = true, Size = new Vector2I(64, 64),
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always, CanvasItemDefaultTextureFilter = Viewport.DefaultCanvasItemTextureFilter.Nearest,
        };
        AddChild(Play);

        _world = new World3D();
        _scene = new SubViewport
        {
            Name = "Escena3D", RenderTargetUpdateMode = SubViewport.UpdateMode.Always, World3D = _world,
            Msaa3D = Viewport.Msaa.Msaa2X, ScreenSpaceAA = Viewport.ScreenSpaceAAEnum.Fxaa, PositionalShadowAtlasSize = 2048,
        };
        AddChild(_scene);
        _overlay = new SubViewport { Name = "Efectos3D", TransparentBg = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Always, World3D = _world };
        AddChild(_overlay);
        ResizeViews();
        GetWindow().SizeChanged += ResizeViews;

        _cam = new Camera3D { Fov = 34, CullMask = 0xFFFFF & ~OverlayLayer, Environment = SceneEnvironment(), Current = true, Far = 120 };
        _scene.AddChild(_cam);
        _overlayCam = new Camera3D { Fov = 34, CullMask = OverlayLayer, Environment = new Environment { BackgroundMode = Environment.BGMode.ClearColor }, Current = true };
        _overlay.AddChild(_overlayCam);

        // Luz direccional: la luna, fría, rasante y con sombras suaves en cascada; también ilumina la niebla.
        var moon = new DirectionalLight3D
        {
            LightColor = new Color("B8CCFF"), LightEnergy = 2.4f, ShadowEnabled = true, ShadowBlur = 1.5f,
            DirectionalShadowMode = DirectionalLight3D.ShadowMode.Parallel4Splits, DirectionalShadowMaxDistance = 60,
            LightVolumetricFogEnergy = 0.5f, LightAngularDistance = 1.5f,
        };
        moon.RotationDegrees = new Vector3(-48, -35, 0);
        _scene.AddChild(moon);
        // El farol del Portador: luz cálida que proyecta sombras y se ve en la niebla.
        _lantern = new OmniLight3D
        {
            LightColor = new Color("FFB45A"), OmniRange = 11, OmniAttenuation = 1.2f, LightEnergy = 3.4f, ShadowEnabled = true,
            LightVolumetricFogEnergy = 2.5f, LightSpecular = 0.8f,
        };
        _scene.AddChild(_lantern);

        _roomRoot = new Node3D { Name = "Sala3D" };
        _scene.AddChild(_roomRoot);
        _actors = new Node3D { Name = "Actores3D" };
        _scene.AddChild(_actors);
        _aimRing = new MeshInstance3D
        {
            Name = "Mira", Layers = OverlayLayer, Visible = false,
            Mesh = new TorusMesh { InnerRadius = 0.32f, OuterRadius = 0.4f, Rings = 32, RingSegments = 6 },
            MaterialOverride = new StandardMaterial3D { ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, AlbedoColor = new Color("FFD36A") },
        };
        _scene.AddChild(_aimRing);

        var sceneLayer = new CanvasLayer { Layer = 0, Name = "CapaEscena" };
        AddChild(sceneLayer);
        // Las dos vistas ocupan toda la pantalla de 480×270 aunque su textura tenga la resolución de la ventana.
        foreach (var texture in new[] { _scene.GetTexture(), _overlay.GetTexture() })
        {
            var rect = new TextureRect
            {
                Texture = texture, TextureFilter = CanvasItem.TextureFilterEnum.Linear,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.Scale, MouseFilter = Control.MouseFilterEnum.Ignore,
            };
            sceneLayer.AddChild(rect);
            rect.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        }

        var spriteLayer = new CanvasLayer { Layer = 1, Name = "CapaPantalla" };
        AddChild(spriteLayer);
        _sprites = new Node2D { Name = "Pantalla", YSortEnabled = true, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
        spriteLayer.AddChild(_sprites);
    }

    /// <summary>La escena 3D se pinta a la resolución real de la ventana; la interfaz sigue a 480×270.</summary>
    private void ResizeViews()
    {
        var size = GetWindow().Size;
        if (size.X < 32) size = new Vector2I(1280, 720);
        _scene.Size = size;
        _overlay.Size = size / 2;
    }

    private static Environment SceneEnvironment()
    {
        var env = new Environment
        {
            BackgroundMode = Environment.BGMode.Color, BackgroundColor = new Color("03070A"),
            AmbientLightSource = Environment.AmbientSource.Color, AmbientLightColor = new Color("3A4E68"), AmbientLightEnergy = 1.1f,
            ReflectedLightSource = Environment.ReflectionSource.Bg,
            TonemapMode = Environment.ToneMapper.Agx, TonemapExposure = 1.5f,
            // Reflejos especulares en pantalla (armaduras, cristales, suelo mojado) y oclusión ambiental.
            SsrEnabled = true, SsrMaxSteps = 48, SsrFadeIn = 0.2f, SsrFadeOut = 2f,
            SsaoEnabled = true, SsaoRadius = 1.2f, SsaoIntensity = 1.6f,
            // Bloom: solo brilla lo emisivo (cristales, runas, ascuas, farol) por encima del umbral HDR.
            GlowEnabled = true, GlowIntensity = 0.9f, GlowStrength = 1.1f, GlowBloom = 0.08f, GlowHdrThreshold = 1.1f,
            GlowBlendMode = Environment.GlowBlendModeEnum.Screen,
            // Luz volumétrica: niebla que recoge la luz de la luna y del farol (rayos entre los árboles).
            VolumetricFogEnabled = true, VolumetricFogDensity = 0.004f, VolumetricFogAlbedo = new Color("9AB0C8"),
            VolumetricFogEmission = new Color("05080C"), VolumetricFogAnisotropy = 0.6f, VolumetricFogLength = 48,
            VolumetricFogTemporalReprojectionEnabled = true,
            FogEnabled = true, FogLightColor = new Color("0A1418"), FogDensity = 0.0025f, FogSkyAffect = 0,
        };
        ColorGrade.Apply(env);
        return env;
    }

    // ---------------------------------------------------------------- coordenadas

    /// <summary>Píxeles del mundo 2D → posición en el suelo 3D.</summary>
    public static Vector3 ToWorld(Vector2 px, float y = 0) => new(px.X / TilePx, y, px.Y / TilePx);

    private Vector2 ViewScale => new(Screen.Width / (float)_scene.Size.X, Screen.Height / (float)_scene.Size.Y);

    /// <summary>Píxeles del mundo 2D → píxeles de la interfaz (480×270).</summary>
    public Vector2 ToScreen(Vector2 px, float height = 0) => _cam.UnprojectPosition(ToWorld(px, height)) * ViewScale;

    /// <summary>Píxeles de la interfaz → punto del suelo en píxeles del mundo 2D (para apuntar con el ratón).</summary>
    public Vector2? ToPlay(Vector2 screen)
    {
        var real = screen / ViewScale;
        var origin = _cam.ProjectRayOrigin(real);
        var dir = _cam.ProjectRayNormal(real);
        if (Mathf.Abs(dir.Y) < 1e-4f) return null;
        var hit = origin + dir * (-origin.Y / dir.Y);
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
    /// Da al actor su modelo 3D y lleva sus dibujos 2D (barras, avisos) a la capa de pantalla. El cuerpo 2D se
    /// oculta: solo sirve para la colisión y la lógica.
    /// </summary>
    public void Track(Node2D actor)
    {
        var anchor = new Node2D { Name = $"Pantalla_{actor.Name}" };
        _sprites.AddChild(anchor);
        foreach (var child in actor.GetChildren().OfType<CanvasItem>().ToList())
        {
            if (child is CollisionShape2D or Light2D) { (child as Light2D)?.Hide(); continue; }
            if (child is AnimatedSprite2D or Sprite2D && actor is IModelActor) { child.Hide(); continue; }
            actor.RemoveChild(child);
            anchor.AddChild(child);
        }
        ActorModel? model = null;
        if (actor is IModelActor m && ModelLibrary.Has(m.ModelId))
        {
            model = ActorModel.Create(m.ModelId, ActorScale);
            _actors.AddChild(model);
        }
        else if (actor is IModelActor missing) GD.PushWarning($"Sin modelo 3D para «{missing.ModelId}»");
        if (actor is PlayerNode hero)
        {
            hero.ScreenLayer = _sprites;
            hero.ScreenOf = p => ToScreen(p);
        }
        var tracked = new Tracked { Actor = actor, Anchor = anchor, Model = model };
        _tracked.Add(tracked);
        Update(tracked, 1);
    }

    private void Update(Tracked t, float dt)
    {
        var actor = t.Actor;
        t.Anchor.Visible = actor.IsInsideTree() && actor.Visible;
        if (!t.Anchor.Visible) return;
        // Las barras y avisos van a la altura de la cabeza del modelo, no a los pies.
        t.Anchor.Position = ToScreen(actor.GlobalPosition, 0).Round();
        t.Anchor.Modulate = actor.Modulate;
        if (t.Model is null || actor is not IModelActor m) return;

        var target = ToWorld(actor.GlobalPosition);
        t.Model.Position = target + (m.Flipped ? new Vector3(0, 0.25f, 0) : Vector3.Zero);
        if (m.Facing.LengthSquared() > 0.01f)
        {
            var yaw = Mathf.Atan2(m.Facing.X, m.Facing.Y);
            t.Model.Rotation = new Vector3(m.Flipped ? Mathf.Pi : 0, Mathf.LerpAngle(t.Model.Rotation.Y, yaw, 1 - Mathf.Exp(-dt * 14)), 0);
        }
        t.Model.Visible = actor.Modulate.A > 0.2f;
        t.Model.SetBase(m.Moving ? "walk" : "idle", m.Moving ? m.MoveSpeedRatio : 1);
        if (m.ActionSerial != t.Serial)
        {
            t.Serial = m.ActionSerial;
            t.Model.Trigger(m.LastAction);
        }
    }

    /// <summary>Solo para pruebas (--galeria): todos los modelos en fila junto al Portador, para revisarlos.</summary>
    public void ShowGallery(IReadOnlyList<string> ids)
    {
        if (Hero is null) return;
        var perRow = Math.Min(ids.Count, 8);
        var start = ToWorld(Hero.GlobalPosition) + new Vector3(-(perRow - 1) * 0.9f, 0, -1.2f);
        var i = 0;
        foreach (var id in ids)
        {
            var model = ActorModel.Create(id, ActorScale);
            model.Position = start + new Vector3(i % 8 * 1.8f, 0, i / 8 * 2.6f);
            _actors.AddChild(model);
            i++;
        }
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
        _reflection?.QueueFree();
        _reflection = null;
        var hasWater = RoomMeshes.Build(_roomRoot, room, SceneLayer);
        if (hasWater)
        {
            _reflection = new PlanarReflection(_cam, _world, RoomMeshes.WaterHeight);
            AddChild(_reflection);
            RoomMeshes.SetReflection(_roomRoot, _reflection.Texture);
        }
        _dynamic = new Node3D { Name = "Dinamico" };
        _roomRoot.AddChild(_dynamic);
        _roomVersion = -1;

        // Los efectos 2D (tajos, proyectiles, nubes) se proyectan sobre el suelo.
        _roomRoot.AddChild(new MeshInstance3D
        {
            Name = "EfectosEnElSuelo", Layers = OverlayLayer,
            Mesh = new PlaneMesh { Size = new Vector2(b.Size.X, b.Size.Y) / TilePx },
            MaterialOverride = new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                AlbedoTexture = Play.GetTexture(), TextureFilter = BaseMaterial3D.TextureFilterEnum.Linear,
                CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            },
            Position = ToWorld(b.GetCenter(), 0.04f),
        });
        // Sonda de reflejos de la sala: da reflejos especulares donde SSR no llega.
        _roomRoot.AddChild(new ReflectionProbe
        {
            Size = new Vector3(b.Size.X / TilePx + 10, 12, b.Size.Y / TilePx + 10), Position = ToWorld(b.GetCenter(), 3),
            UpdateMode = ReflectionProbe.UpdateModeEnum.Once, Intensity = 0.6f, EnableShadows = false,
        });

        if (Hero is not null) _target = ToWorld(Hero.GlobalPosition);
        PlaceCamera(1);
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        for (var i = _tracked.Count - 1; i >= 0; i--)
        {
            var t = _tracked[i];
            if (!IsInstanceValid(t.Actor) || t.Actor.IsQueuedForDeletion())
            {
                t.Anchor.QueueFree();
                if (t.Model is not null)
                {
                    // El modelo se queda a terminar su animación de muerte.
                    var model = t.Model;
                    model.Trigger("death");
                    GetTree().CreateTimer(1.4).Timeout += () => { if (IsInstanceValid(model)) model.QueueFree(); };
                }
                _tracked.RemoveAt(i);
                continue;
            }
            Update(t, dt);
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
            _lantern.Position = ToWorld(Hero.GlobalPosition, 2.2f);
            _lantern.LightEnergy = 2.2f + 2.2f * ratio;
            // Ventana en las copas alrededor del Portador (y de lo que tiene cerca).
            var heroUv = _cam.UnprojectPosition(ToWorld(Hero.GlobalPosition, 0.9f)) / _scene.Size;
            RenderingServer.GlobalShaderParameterSet("hero_screen", heroUv);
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
        _cam.Position = look + CameraOffset * Zoom;
        _cam.LookAt(look);
        _overlayCam.Transform = _cam.Transform;
    }
}
