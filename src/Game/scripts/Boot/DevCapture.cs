using Godot;
using LaUltimaLlama.Game.Boot;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Game.World;

namespace LaUltimaLlama.Game.Dev;

/// <summary>
/// Herramienta de desarrollo. Solo actúa si se arranca con argumentos tras «--»:
/// --capture=carpeta --at=1,3,6 hace capturas en esos segundos y cierra;
/// --dialogo=id abre ese diálogo a los 3 s; --galeria[=heroes|criaturas] pone los modelos 3D en fila; --sin-dialogos marca la historia como vista; --zoom=0.5 acerca la cámara;
/// --autoplay mueve al Portador hacia el enemigo más cercano y ataca, para probar el combate sin manos.
/// </summary>
public partial class DevCapture : Node
{
    private string? _folder;
    private readonly Queue<float> _shots = new();
    private bool _autoplay;
    private float _time;
    private int _index;
    private int _attack;
    private string? _goto;
    private bool _god;
    private bool _mesa;
    private bool _talking;
    private string? _dialogue;
    private string? _gallery;
    private float _zoom = 1f;
    private Vector2? _mouse;
    private readonly List<float> _deaths = [];
    private readonly List<(float At, string Action)> _keys = [];

    /// <summary>True si la herramienta controla la partida (no se esconde el cursor).</summary>
    public static bool Active { get; private set; }

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        foreach (var arg in OS.GetCmdlineUserArgs())
        {
            if (arg.StartsWith("--capture=")) _folder = arg["--capture=".Length..];
            if (arg.StartsWith("--at=")) foreach (var s in arg[5..].Split(',')) _shots.Enqueue(float.Parse(s, System.Globalization.CultureInfo.InvariantCulture));
            if (arg == "--autoplay") _autoplay = true;
            if (arg.StartsWith("--goto=")) _goto = arg["--goto=".Length..];
            if (arg == "--god") _god = true;
            if (arg == "--mesa") _mesa = true;
            if (arg.StartsWith("--dialogo=")) _dialogue = arg["--dialogo=".Length..];
            if (arg.StartsWith("--galeria")) _gallery = arg.Contains('=') ? arg[(arg.IndexOf('=') + 1)..] : "todo";
            if (arg == "--sin-dialogos")
            {
                var story = Composition.CompositionRoot.Services.Story;
                Task.Run(() => story.MarkSeenAsync(story.All.Keys)).Wait();
            }
            if (arg.StartsWith("--zoom=")) _zoom = float.Parse(arg["--zoom=".Length..], System.Globalization.CultureInfo.InvariantCulture);
            if (arg.StartsWith("--die="))
            {
                foreach (var t in arg["--die=".Length..].Split(','))
                    _deaths.Add(float.Parse(t, System.Globalization.CultureInfo.InvariantCulture));
            }
            if (arg.StartsWith("--keys="))
                foreach (var pair in arg["--keys=".Length..].Split(','))
                {
                    var kv = pair.Split(':');
                    _keys.Add((float.Parse(kv[0], System.Globalization.CultureInfo.InvariantCulture), kv[1]));
                }
            if (arg.StartsWith("--mouse="))
            {
                var xy = arg["--mouse=".Length..].Split(',');
                _mouse = new Vector2(float.Parse(xy[0]), float.Parse(xy[1]));
            }
        }
        Active = _folder is not null || _autoplay;
        if (_folder is not null) DirAccess.MakeDirRecursiveAbsolute(_folder);
    }

    public override void _Process(double delta)
    {
        _time += (float)delta;
        var root = GetTree().Root.GetNodeOrNull<GameRoot>("Main");
        if (root is not null && _god) root.DebugGodMode = true;
        if (root is not null && _goto is not null && _time > 1.2f && root.Room is not null)
        {
            root.DebugGoTo(_goto);
            _goto = null;
        }
        if (root is not null && _zoom != 1f) root.DebugZoom(_zoom);
        if (root is not null && _gallery is not null && _time > 3f && root.Room is not null)
        {
            root.DebugGallery(_gallery);
            _gallery = null;
        }
        if (root is not null && _dialogue is not null && _time > 3f && root.Room is not null)
        {
            root.DebugDialogue(_dialogue);
            _dialogue = null;
        }
        if (root is not null && _mesa && _time > 3f)
        {
            root.DebugOpenLoadout();
            _mesa = false;
        }
        if (_mouse is { } m) GetViewport().WarpMouse(m);
        if (root is not null && _deaths.Count > 0 && _time > _deaths[0])
        {
            root.DebugKill();
            _deaths.RemoveAt(0);
        }
        foreach (var key in _keys.Where(k => _time > k.At).ToList())
        {
            _keys.Remove(key);
            Input.ActionPress(key.Action);
            GetTree().CreateTimer(0.1).Timeout += () => Input.ActionRelease(key.Action);
        }
        if (_autoplay) Drive();
        if (_folder is null) return;
        if (_shots.Count > 0 && _time >= _shots.Peek())
        {
            _shots.Dequeue();
            GetViewport().GetTexture().GetImage().SavePng($"{_folder}/captura_{_index++:00}.png");
        }
        if (_shots.Count == 0) GetTree().Quit();
    }

    private void Drive()
    {
        // Pasa los diálogos solo, para que las pruebas sin manos no se queden esperando.
        if (_talking) Input.ActionRelease(InputSetup.Interact);
        _talking = GetTree().Root.GetNodeOrNull<GameRoot>("Main") is { InDialogue: true };
        if (_talking)
        {
            if ((int)(_time * 3) % 2 == 0) Input.ActionPress(InputSetup.Interact);
            return;
        }
        foreach (var a in new[] { InputSetup.Left, InputSetup.Right, InputSetup.Up, InputSetup.Down }) Input.ActionRelease(a);
        for (var i = 1; i <= 4; i++) Input.ActionRelease($"attack_{i}");
        Input.ActionRelease(InputSetup.Basic);
        if (GetTree().Root.GetNodeOrNull<GameRoot>("Main") is not { } root || root.Room is null || root.Hero is null) return;
        var hero = root.Hero.Position;
        var target = root.Room.Enemies.Where(e => !e.Model.IsDefeated).OrderBy(e => e.Position.DistanceTo(hero)).FirstOrDefault();
        Vector2 goal;
        if (target is not null) goal = target.Position;
        else
        {
            var run = root.Run;
            var door = root.Room.Template.Doors.Where(d => root.Room.UsedDoors.Contains(d.Direction))
                .OrderBy(d => run is not null && run.Visited.Contains(run.Current.Step(d.Direction)) ? 1 : 0)
                .ThenBy(d => (int)d.Direction).FirstOrDefault();
            if (door is null) return;
            goal = RoomView.TileCenter(door.Tiles[0]) + new Vector2(door.Direction.Delta().X, door.Direction.Delta().Y) * 12;
        }
        var to = goal - hero;
        root.Hero.AimOverride = _mouse is not null ? null : target is not null ? target.Position - hero : to;
        if (to.Length() > (target is null ? 2 : 20))
        {
            if (to.X < -4) Input.ActionPress(InputSetup.Left);
            if (to.X > 4) Input.ActionPress(InputSetup.Right);
            if (to.Y < -4) Input.ActionPress(InputSetup.Up);
            if (to.Y > 4) Input.ActionPress(InputSetup.Down);
        }
        if (target is not null && (int)(_time * 4) != _attack)
        {
            _attack = (int)(_time * 4);
            Input.ActionPress(_attack % 2 == 0 ? InputSetup.Basic : $"attack_{_attack / 2 % 4 + 1}");
        }
    }

}
