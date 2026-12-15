using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Rooms;

/// <summary>
/// Genera el mapa de un mundo a partir de una semilla: misma semilla, mismo mapa.
/// Las salas crecen desde el inicio sin formar bucles; el jefe va al callejón sin salida más lejano
/// y el tesoro a otro callejón. Cada sala usa una plantilla con puertas en todos los lados que necesita.
/// </summary>
public sealed class FloorGenerator
{
    private const int MaxAttempts = 200;
    private readonly IReadOnlyList<RoomTemplate> _templates;

    public FloorGenerator(IEnumerable<RoomTemplate> templates)
    {
        _templates = templates.ToList();
        foreach (var type in new[] { RoomType.Start, RoomType.Combat, RoomType.Treasure, RoomType.Boss })
        {
            if (_templates.All(t => t.Type != type))
                throw new ArgumentException($"Falta al menos una plantilla de tipo {type}.", nameof(templates));
        }
    }

    public FloorPlan Generate(int seed, FloorSettings settings)
    {
        if (settings.RoomCount < 4) throw new ArgumentOutOfRangeException(nameof(settings), "Hacen falta al menos 4 salas.");
        var random = new Random(seed);
        for (var attempt = 0; attempt < MaxAttempts; attempt++)
        {
            var plan = TryGenerate(random, seed, settings);
            if (plan is not null) return plan;
        }
        throw new InvalidOperationException($"No se ha podido generar un mapa con la semilla {seed}.");
    }

    private FloorPlan? TryGenerate(Random random, int seed, FloorSettings settings)
    {
        var cells = GrowLayout(random, settings.RoomCount);
        if (cells is null) return null;

        var start = new GridPos(0, 0);
        var depth = Depths(cells, start);
        var deadEnds = cells.Where(c => c != start && Neighbors(cells, c).Count == 1)
            .OrderByDescending(c => depth[c]).ThenBy(c => c.X).ThenBy(c => c.Y).ToList();
        if (deadEnds.Count < 2) return null;

        var boss = deadEnds[0];
        var treasure = deadEnds[random.Next(1, deadEnds.Count)];

        var rooms = new Dictionary<GridPos, PlannedRoom>();
        foreach (var cell in cells.OrderBy(c => depth[c]).ThenBy(c => c.X).ThenBy(c => c.Y))
        {
            var type = cell == start ? RoomType.Start
                : cell == boss ? RoomType.Boss
                : cell == treasure ? RoomType.Treasure
                : RoomType.Combat;
            var doors = Neighbors(cells, cell);
            var candidates = _templates.Where(t => t.Type == type && doors.IsSubsetOf(t.DoorDirections)).ToList();
            if (candidates.Count == 0) return null;

            var template = candidates[random.Next(candidates.Count)];
            var spawns = type == RoomType.Combat
                ? template.EnemySpawns.Select(tile => new EnemySpawn(
                    tile,
                    settings.Families[random.Next(settings.Families.Count)],
                    LevelFor(depth[cell], settings, random))).ToList()
                : [];
            rooms[cell] = new PlannedRoom(cell, template, doors, depth[cell], spawns);
        }
        return new FloorPlan(rooms, start, boss, seed);
    }

    /// <summary>Nivel del enemigo: base del mundo + profundidad + expediciones previas, con algo de azar.</summary>
    public static int LevelFor(int depth, FloorSettings s, Random random)
    {
        var level = s.BaseLevel + depth * s.LevelPerDepth + (s.ExpeditionNumber - 1) * s.LevelPerExpedition
                    + random.Next(0, s.LevelSpread + 1);
        return Math.Clamp(level, 1, s.MaxLevel);
    }

    private static HashSet<GridPos>? GrowLayout(Random random, int count)
    {
        var cells = new HashSet<GridPos> { new(0, 0) };
        var frontier = new List<GridPos> { new(0, 0) };
        var guard = 0;
        while (cells.Count < count)
        {
            if (++guard > count * 50) return null;
            var from = frontier[random.Next(frontier.Count)];
            var next = from.Step(DirectionExtensions.All[random.Next(4)]);
            // Solo se añade si toca a una única sala: así no hay bucles ni bloques compactos.
            if (cells.Contains(next) || Neighbors(cells, next).Count != 1) continue;
            cells.Add(next);
            frontier.Add(next);
        }
        return cells;
    }

    private static HashSet<Direction> Neighbors(HashSet<GridPos> cells, GridPos cell) =>
        DirectionExtensions.All.Where(d => cells.Contains(cell.Step(d))).ToHashSet();

    private static Dictionary<GridPos, int> Depths(HashSet<GridPos> cells, GridPos start)
    {
        var depth = new Dictionary<GridPos, int> { [start] = 0 };
        var queue = new Queue<GridPos>([start]);
        while (queue.Count > 0)
        {
            var c = queue.Dequeue();
            foreach (var d in DirectionExtensions.All)
            {
                var n = c.Step(d);
                if (cells.Contains(n) && !depth.ContainsKey(n))
                {
                    depth[n] = depth[c] + 1;
                    queue.Enqueue(n);
                }
            }
        }
        return depth;
    }
}
