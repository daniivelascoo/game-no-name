using Godot;

namespace LaUltimaLlama.Game.Render3D;

/// <summary>
/// Carga los modelos 3D de art/models (tools/modelos3d): personajes con esqueleto y animaciones
/// (<see cref="ActorModel"/>) y piezas del escenario como mallas listas para MultiMesh (<see cref="Prop"/>).
/// </summary>
public static class ModelLibrary
{
    private static readonly Dictionary<string, ArrayMesh> Props = [];
    private static readonly Dictionary<string, string[]> SurfaceNames = [];

    /// <summary>Nombre del material original de cada superficie de una pieza (p. ej. «rune» en la piedra rúnica).</summary>
    public static string[] Surfaces(string id)
    {
        Prop(id);
        return SurfaceNames[id];
    }

    public static bool Has(string id) => ResourceLoader.Exists($"res://art/models/{id}.glb");

    /// <summary>Pieza del escenario como una sola malla con los materiales del juego en cada superficie.</summary>
    public static ArrayMesh Prop(string id)
    {
        if (Props.TryGetValue(id, out var cached)) return cached;
        var scene = GD.Load<PackedScene>($"res://art/models/props/{id}.glb").Instantiate();
        var source = MaterialLibrary.All<MeshInstance3D>(scene).First();
        var mesh = (ArrayMesh)source.Mesh.Duplicate();
        var names = new string[mesh.GetSurfaceCount()];
        for (var s = 0; s < mesh.GetSurfaceCount(); s++)
        {
            names[s] = mesh.SurfaceGetMaterial(s)?.ResourceName ?? "stone";
            mesh.SurfaceSetMaterial(s, MaterialLibrary.For(names[s], scenery: true));
        }
        SurfaceNames[id] = names;
        scene.QueueFree();
        return Props[id] = mesh;
    }
}

/// <summary>
/// Un personaje 3D animado. Reproduce en bucle su estado base (idle o walk) y encima las acciones de un solo
/// golpe (attack, cast, hurt, death), y vuelve solo al estado base al acabar.
/// </summary>
public partial class ActorModel : Node3D
{
    private AnimationPlayer? _player;
    private string _base = "idle";
    private string? _oneShot;

    public string Id { get; private set; } = "";
    public bool Dead { get; private set; }

    public static ActorModel Create(string id, float scale = 1f)
    {
        var model = new ActorModel { Name = $"Modelo_{id}", Id = id };
        var scene = GD.Load<PackedScene>($"res://art/models/{id}.glb").Instantiate<Node3D>();
        // El modelo mira a -Y en Blender, que en glTF es +Z: en Godot mira hacia +Z (hacia la cámara).
        scene.Scale = Vector3.One * scale;
        model.AddChild(scene);
        MaterialLibrary.Apply(scene, scenery: false);
        foreach (var mesh in MaterialLibrary.All<MeshInstance3D>(scene)) mesh.CastShadow = GeometryInstance3D.ShadowCastingSetting.On;
        model._player = MaterialLibrary.All<AnimationPlayer>(scene).FirstOrDefault();
        if (model._player is not null)
        {
            foreach (var name in model._player.GetAnimationList())
            {
                var anim = model._player.GetAnimation(name);
                anim.LoopMode = name.EndsWith("_loop") ? Animation.LoopModeEnum.Linear : Animation.LoopModeEnum.None;
            }
            model._player.AnimationFinished += model.OnFinished;
            model.PlayBase();
        }
        return model;
    }

    /// <summary>Estado base: «idle» o «walk». <paramref name="speed"/> ajusta el paso al movimiento real.</summary>
    public void SetBase(string state, float speed = 1f)
    {
        if (_player is null || Dead) return;
        _player.SpeedScale = speed;
        if (_base == state) return;
        _base = state;
        if (_oneShot is null) PlayBase();
    }

    /// <summary>Acción de un solo golpe: «attack», «cast», «hurt» o «death».</summary>
    public void Trigger(string action)
    {
        if (_player is null || Dead) return;
        var name = Find(action);
        if (name is null) return;
        _oneShot = action;
        _player.SpeedScale = 1;
        _player.Play(name, 0.06);
        if (action == "death") Dead = true;
    }

    private void PlayBase()
    {
        if (_player is null) return;
        var name = Find(_base) ?? Find("idle");
        if (name is not null) _player.Play(name, 0.15);
    }

    private string? Find(string state)
    {
        if (_player is null) return null;
        foreach (var candidate in new[] { $"{state}_loop", state })
            if (_player.HasAnimation(candidate)) return candidate;
        return _player.GetAnimationList().FirstOrDefault(a => a.EndsWith($"/{state}_loop") || a.EndsWith($"/{state}"));
    }

    private void OnFinished(StringName name)
    {
        if (Dead) return;
        _oneShot = null;
        PlayBase();
    }
}
