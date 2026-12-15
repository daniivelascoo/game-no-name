using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Rooms;

/// <summary>
/// Lee una plantilla de sala en texto. Cabecera «clave: valor», una línea «---» y después la forma:
/// <code>
/// ' ' bosque (fuera)   '#' árbol   '.' suelo   ',' hierba alta   'm' musgo   'o' roca   'w' agua
/// '^' 'v' '&lt;' '&gt;' puertas norte, sur, oeste, este (en el borde)
/// 'e' enemigo   'p' inicio del jugador   'b' jefe   'c' cofre   'r' runa (bloquea el paso)
/// </code>
/// </summary>
public static class RoomTemplateParser
{
    public static RoomTemplate Parse(string text)
    {
        var lines = text.Replace("\r", "").Split('\n');
        var separator = Array.IndexOf(lines, "---");
        if (separator < 0) throw new FormatException("Falta la línea «---» entre la cabecera y la forma.");

        var header = lines[..separator]
            .Where(l => l.Contains(':'))
            .ToDictionary(l => l[..l.IndexOf(':')].Trim(), l => l[(l.IndexOf(':') + 1)..].Trim());
        var id = Required(header, "id", "?");
        var name = header.GetValueOrDefault("name", id);
        var type = Required(header, "type", id) switch
        {
            "start" => RoomType.Start,
            "combat" => RoomType.Combat,
            "treasure" => RoomType.Treasure,
            "boss" => RoomType.Boss,
            var other => throw new FormatException($"[{id}] Tipo de sala desconocido: {other}."),
        };

        var rows = lines[(separator + 1)..].Reverse().SkipWhile(string.IsNullOrWhiteSpace).Reverse().ToList();
        if (rows.Count == 0) throw new FormatException($"[{id}] La sala no tiene forma.");
        var width = rows.Max(r => r.Length);
        var height = rows.Count;

        var tiles = new TileKind[width, height];
        var doorTiles = new Dictionary<Direction, List<GridPos>>();
        var spawns = new List<GridPos>();
        var chests = new List<GridPos>();
        var runes = new List<GridPos>();
        GridPos? playerStart = null, bossSpawn = null;

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var c = x < rows[y].Length ? rows[y][x] : ' ';
                var p = new GridPos(x, y);
                tiles[x, y] = c switch
                {
                    ' ' => TileKind.Void,
                    '#' => TileKind.Wall,
                    '.' or 'e' or 'p' or 'b' or 'c' => TileKind.Floor,
                    ',' => TileKind.TallGrass,
                    'm' => TileKind.Moss,
                    'o' or 'r' => TileKind.Rock,
                    'w' => TileKind.Water,
                    '^' or 'v' or '<' or '>' => TileKind.Door,
                    _ => throw new FormatException($"[{id}] Carácter desconocido «{c}» en {p}."),
                };
                switch (c)
                {
                    case 'e': spawns.Add(p); break;
                    case 'p': playerStart = p; break;
                    case 'b': bossSpawn = p; break;
                    case 'c': chests.Add(p); break;
                    case 'r': runes.Add(p); break;
                    case '^': AddDoor(doorTiles, Direction.North, p); break;
                    case 'v': AddDoor(doorTiles, Direction.South, p); break;
                    case '<': AddDoor(doorTiles, Direction.West, p); break;
                    case '>': AddDoor(doorTiles, Direction.East, p); break;
                }
            }
        }

        var doors = doorTiles.Select(kv => new DoorSocket(kv.Key, kv.Value)).ToList();
        var template = new RoomTemplate(id, name, type, tiles, doors, spawns, playerStart, bossSpawn, chests, runes);
        Validate(template);
        return template;
    }

    private static void AddDoor(Dictionary<Direction, List<GridPos>> doors, Direction d, GridPos p)
    {
        if (!doors.TryGetValue(d, out var list)) doors[d] = list = [];
        list.Add(p);
    }

    private static string Required(Dictionary<string, string> header, string key, string id) =>
        header.TryGetValue(key, out var value) && value.Length > 0
            ? value
            : throw new FormatException($"[{id}] Falta «{key}» en la cabecera.");

    private static void Validate(RoomTemplate t)
    {
        string Fail(string why) => throw new FormatException($"[{t.Id}] {why}");

        if (t.Doors.Count == 0) Fail("La sala necesita al menos una puerta.");
        foreach (var door in t.Doors)
        {
            foreach (var tile in door.Tiles)
            {
                var onEdge = door.Direction switch
                {
                    Direction.North => tile.Y == 0,
                    Direction.South => tile.Y == t.Height - 1,
                    Direction.West => tile.X == 0,
                    Direction.East => tile.X == t.Width - 1,
                    _ => false,
                };
                if (!onEdge) Fail($"La puerta {door.Direction} en {tile} no está en el borde de la sala.");
                if (!t.At(tile.Step(door.Direction.Opposite())).IsWalkable())
                    Fail($"La puerta {door.Direction} en {tile} no da a suelo pisable.");
            }
        }

        switch (t.Type)
        {
            case RoomType.Start when t.PlayerStart is null: Fail("Una sala de inicio necesita 'p'."); break;
            case RoomType.Boss when t.BossSpawn is null: Fail("La sala del jefe necesita 'b'."); break;
            case RoomType.Combat when t.EnemySpawns.Count == 0: Fail("Una sala de combate necesita algún 'e'."); break;
            case RoomType.Treasure when t.Chests.Count == 0: Fail("Una sala de tesoro necesita un 'c'."); break;
        }

        // Todo el suelo debe estar conectado: si no, habría zonas imposibles de alcanzar.
        var start = t.Doors[0].Entry;
        var seen = new HashSet<GridPos> { start };
        var queue = new Queue<GridPos>([start]);
        while (queue.Count > 0)
        {
            var p = queue.Dequeue();
            foreach (var d in DirectionExtensions.All)
            {
                var n = p.Step(d);
                if (t.At(n).IsWalkable() && seen.Add(n)) queue.Enqueue(n);
            }
        }
        if (seen.Count != t.WalkableCount)
            Fail($"Hay {t.WalkableCount - seen.Count} casillas de suelo que no se pueden alcanzar.");
    }
}
