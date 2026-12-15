using Godot;
using LaUltimaLlama.Domain.Rooms;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Game.Actors;

namespace LaUltimaLlama.Game.World;

/// <summary>
/// Una sala dibujada en pantalla: bloques, bordes de vegetación, puertas con zarzas mientras quedan enemigos,
/// runas, cofres y luciérnagas. Traduce entre casillas del dominio y píxeles de Godot.
/// </summary>
public partial class RoomView : Node2D
{
    private const int Margin = 3;
    private TileMapLayer _ground = null!;
    private TileMapLayer _rims = null!;
    private TileMapLayer _gates = null!;
    private readonly HashSet<GridPos> _burned = [];
    private readonly Dictionary<GridPos, bool> _runes = [];

    public RoomTemplate Template { get; private set; } = null!;
    public IReadOnlySet<Direction> UsedDoors { get; private set; } = new HashSet<Direction>();
    public Node2D Actors { get; private set; } = null!;
    public Node2D Effects { get; private set; } = null!;
    public List<EnemyNode> Enemies { get; } = [];
    public bool Locked { get; private set; }
    public int RunesLit => _runes.Values.Count(lit => lit);

    public Rect2 Bounds => new(-Margin * TileAtlas.Size, -Margin * TileAtlas.Size,
        (Template.Width + Margin * 2) * TileAtlas.Size, (Template.Height + Margin * 2) * TileAtlas.Size);

    public void Build(RoomTemplate template, IReadOnlySet<Direction> usedDoors, bool chestOpened)
    {
        Template = template;
        UsedDoors = usedDoors;
        var tiles = TileAtlas.Build();
        _ground = new TileMapLayer { TileSet = tiles, Name = "Suelo" };
        _rims = new TileMapLayer { TileSet = tiles, Name = "Bordes", CollisionEnabled = false, ZIndex = 1 };
        _gates = new TileMapLayer { TileSet = tiles, Name = "Zarzas", ZIndex = 1 };
        AddChild(_ground);
        AddChild(_rims);
        AddChild(_gates);

        for (var y = -Margin; y < template.Height + Margin; y++)
        {
            for (var x = -Margin; x < template.Width + Margin; x++)
            {
                var p = new GridPos(x, y);
                var kind = KindAt(p);
                var tile = kind == TileKind.Wall && IsThicket(p) ? TileAtlas.For(TileKind.Void, x, y) : TileAtlas.For(kind, x, y);
                _ground.SetCell(new Vector2I(x, y), 0, new Vector2I(tile, 0));
                if (kind.IsWalkable()) AddRims(p);
            }
        }

        foreach (var chest in template.Chests)
            _ground.SetCell(V(chest), 0, new Vector2I(chestOpened ? TileAtlas.ChestOpen : TileAtlas.ChestClosed, 0));
        foreach (var rune in template.Runes)
        {
            _runes[rune] = false;
            _ground.SetCell(V(rune), 0, new Vector2I(TileAtlas.RuneOff, 0));
        }

        Actors = new Node2D { Name = "Actores", YSortEnabled = true, ZIndex = 2 };
        Effects = new Node2D { Name = "Efectos", ZIndex = 3 };
        AddChild(Actors);
        AddChild(Effects);
        AddFireflies();
    }

    /// <summary>Tipo de casilla, teniendo en cuenta que las puertas que no se usan son bosque.</summary>
    public TileKind KindAt(GridPos p)
    {
        var kind = Template.At(p);
        if (kind != TileKind.Door) return kind;
        var door = Template.Doors.FirstOrDefault(d => d.Tiles.Contains(p));
        return door is not null && UsedDoors.Contains(door.Direction) ? TileKind.Door : TileKind.Void;
    }

    public bool IsOnLiveMoss(Vector2 position)
    {
        var p = TileOf(position);
        return KindAt(p) == TileKind.Moss && !_burned.Contains(p);
    }

    public bool BlocksProjectiles(Vector2 position)
    {
        var p = TileOf(position);
        var kind = KindAt(p);
        return kind is TileKind.Void or TileKind.Wall or TileKind.Rock || _runes.ContainsKey(p) || (Locked && kind == TileKind.Door);
    }

    /// <summary>Quema el musgo en un círculo: el Rey Moho deja de regenerarse ahí.</summary>
    public void BurnMoss(Vector2 center, float radius)
    {
        var c = TileOf(center);
        var r = (int)Math.Ceiling(radius / TileAtlas.Size);
        for (var y = c.Y - r; y <= c.Y + r; y++)
        {
            for (var x = c.X - r; x <= c.X + r; x++)
            {
                var p = new GridPos(x, y);
                if (KindAt(p) != TileKind.Moss || _burned.Contains(p) || TileCenter(p).DistanceTo(center) > radius + 8) continue;
                _burned.Add(p);
                _ground.SetCell(V(p), 0, new Vector2I(TileAtlas.BurnedMoss, 0));
            }
        }
    }

    public void SetRunesLit(bool lit)
    {
        foreach (var rune in _runes.Keys.ToList()) SetRune(rune, lit);
    }

    /// <summary>Apaga la runa que haya en esa posición. Devuelve true si había una encendida.</summary>
    public bool ExtinguishRuneAt(Vector2 position)
    {
        var p = TileOf(position);
        if (!_runes.TryGetValue(p, out var lit) || !lit) return false;
        SetRune(p, false);
        return true;
    }

    private void SetRune(GridPos rune, bool lit)
    {
        _runes[rune] = lit;
        _ground.SetCell(V(rune), 0, new Vector2I(lit ? TileAtlas.RuneOn : TileAtlas.RuneOff, 0));
        var light = GetNodeOrNull<PointLight2D>($"Runa{rune.X}_{rune.Y}");
        if (lit && light is null)
        {
            AddChild(new PointLight2D
            {
                Name = $"Runa{rune.X}_{rune.Y}", Position = TileCenter(rune), Texture = Fx.Light,
                Color = new Color("D8FF60"), Energy = 0.9f, TextureScale = 0.5f,
            });
        }
        else if (!lit) light?.QueueFree();
    }

    public void OpenChest(GridPos chest) => _ground.SetCell(V(chest), 0, new Vector2I(TileAtlas.ChestOpen, 0));

    /// <summary>Cierra o abre las puertas con zarzas.</summary>
    public void SetLocked(bool locked)
    {
        Locked = locked;
        _gates.Clear();
        if (!locked) return;
        foreach (var door in Template.Doors.Where(d => UsedDoors.Contains(d.Direction)))
            foreach (var tile in door.Tiles) _gates.SetCell(V(tile), 0, new Vector2I(TileAtlas.Bramble, 0));
    }

    public static Vector2 TileCenter(GridPos p) => new(p.X * TileAtlas.Size + TileAtlas.Size / 2f, p.Y * TileAtlas.Size + TileAtlas.Size / 2f);

    public static GridPos TileOf(Vector2 position) =>
        new((int)Math.Floor(position.X / TileAtlas.Size), (int)Math.Floor(position.Y / TileAtlas.Size));

    private static Vector2I V(GridPos p) => new(p.X, p.Y);

    private void AddRims(GridPos p)
    {
        void Rim(Direction d, int tile)
        {
            var n = p.Step(d);
            var kind = KindAt(n);
            if (kind is TileKind.Void || (kind is TileKind.Wall && IsThicket(n))) _rims.SetCell(V(p), 0, new Vector2I(tile, 0));
        }
        Rim(Direction.North, TileAtlas.RimN);
        Rim(Direction.South, TileAtlas.RimS);
        Rim(Direction.West, TileAtlas.RimW);
        Rim(Direction.East, TileAtlas.RimE);
    }

    /// <summary>Un árbol rodeado de más árboles se dibuja como bosque espeso, no como árbol suelto.</summary>
    private bool IsThicket(GridPos p) =>
        DirectionExtensions.All.Count(d => KindAt(p.Step(d)) is TileKind.Wall or TileKind.Void) >= 2;

    private void AddFireflies()
    {
        var random = new Random(Template.Id.GetHashCode());
        var floor = new List<GridPos>();
        for (var y = 0; y < Template.Height; y++)
            for (var x = 0; x < Template.Width; x++)
                if (Template.At(new GridPos(x, y)).IsWalkable()) floor.Add(new GridPos(x, y));
        for (var i = 0; i < Math.Min(7, floor.Count / 40); i++)
            AddChild(new Firefly(TileCenter(floor[random.Next(floor.Count)]), random.Next()));
    }
}

/// <summary>Luciérnaga: una luz pequeña que vaga despacio y parpadea.</summary>
public partial class Firefly(Vector2 home, int seed) : Node2D
{
    private readonly Random _random = new(seed);
    private float _t;
    private PointLight2D _light = null!;

    public override void _Ready()
    {
        Position = home;
        ZIndex = 4;
        AddChild(new Sprite2D { Texture = Fx.Soft, Modulate = new Color("FFF6A0"), Scale = new Vector2(0.5f, 0.5f) });
        _light = new PointLight2D { Texture = Fx.Light, Color = new Color("E8FF90"), Energy = 0.5f, TextureScale = 0.25f };
        AddChild(_light);
        _t = (float)_random.NextDouble() * 10;
    }

    public override void _Process(double delta)
    {
        _t += (float)delta;
        Position = home + new Vector2(MathF.Sin(_t * 0.7f) * 18, MathF.Sin(_t * 1.1f + 1) * 12);
        _light.Energy = 0.35f + 0.25f * MathF.Sin(_t * 3);
    }
}
