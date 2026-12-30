using Godot;

namespace LaUltimaLlama.Game.Render3D;

/// <summary>
/// Reflejo planar (D-046): una segunda cámara, reflejada respecto al plano del agua, pinta la escena en su propia
/// vista. El sombreador del agua (shaders/water.gdshader) la lee en coordenadas de pantalla. La cámara reflejada
/// no ve el agua (capa propia) para no reflejarse a sí misma.
/// </summary>
public partial class PlanarReflection : Node
{
    public const uint WaterLayer = 1 << 5;

    private SubViewport _view = null!;
    private Camera3D _mirror = null!;
    private readonly Camera3D _main;
    private readonly float _height;

    public PlanarReflection(Camera3D main, World3D world, float height)
    {
        _main = main;
        _height = height;
        _view = new SubViewport { Name = "Reflejo", World3D = world, RenderTargetUpdateMode = SubViewport.UpdateMode.Always, Msaa3D = Viewport.Msaa.Disabled };
        _mirror = new Camera3D { Current = true, CullMask = 0xFFFFF & ~WaterLayer, Environment = main.Environment };
        _view.AddChild(_mirror);
    }

    public Texture2D Texture => _view.GetTexture();

    public override void _Ready() => AddChild(_view);

    public override void _Process(double delta)
    {
        // La mitad de resolución basta: el reflejo se distorsiona con las ondas.
        var size = (Vector2I)(_main.GetViewport().GetVisibleRect().Size / 2);
        if (_view.Size != size) _view.Size = size;
        _mirror.Fov = _main.Fov;
        _mirror.Near = _main.Near;
        var t = _main.GlobalTransform;
        var pos = t.Origin;
        pos.Y = 2 * _height - pos.Y;
        var forward = -t.Basis.Z;
        forward.Y = -forward.Y;
        var up = t.Basis.Y;
        up.Y = -up.Y;
        _mirror.GlobalTransform = Transform3D.Identity.Translated(pos).LookingAt(pos + forward, -up);
    }
}
