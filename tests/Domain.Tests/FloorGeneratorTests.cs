using LaUltimaLlama.Domain.Rooms;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Tests;

public class FloorGeneratorTests
{
    private static readonly FloorSettings Settings = new([new EnemyFamilyId("setas"), new EnemyFamilyId("escarabajos")]);
    private readonly FloorGenerator _generator = new(RoomContent.Forest);

    [Fact]
    public void Same_seed_gives_the_same_map()
    {
        var a = _generator.Generate(42, Settings);
        var b = _generator.Generate(42, Settings);

        Assert.Equal(Describe(a), Describe(b));
    }

    [Fact]
    public void Different_seeds_give_different_maps()
    {
        var maps = Enumerable.Range(0, 10).Select(s => Describe(_generator.Generate(s, Settings))).Distinct().Count();

        Assert.True(maps > 5);
    }

    [Fact]
    public void Every_map_is_consistent()
    {
        for (var seed = 0; seed < 300; seed++)
        {
            var plan = _generator.Generate(seed, Settings);

            Assert.Equal(Settings.RoomCount, plan.Rooms.Count);
            Assert.Equal(RoomType.Start, plan[plan.Start].Type);
            Assert.Equal(RoomType.Boss, plan[plan.Boss].Type);
            Assert.Single(plan.Rooms.Values, r => r.Type == RoomType.Treasure);
            Assert.Single(plan[plan.Boss].Doors);

            foreach (var room in plan.Rooms.Values)
            {
                Assert.True(room.Doors.IsSubsetOf(room.Template.DoorDirections), $"Semilla {seed}: {room.Template.Id} sin puerta.");
                foreach (var d in room.Doors)
                    Assert.Contains(d.Opposite(), plan.Neighbor(room.Cell, d).Doors);
            }
        }
    }

    [Fact]
    public void Boss_is_the_farthest_dead_end()
    {
        for (var seed = 0; seed < 100; seed++)
        {
            var plan = _generator.Generate(seed, Settings);
            var deepestDeadEnd = plan.Rooms.Values.Where(r => r.Doors.Count == 1 && r.Type != RoomType.Start).Max(r => r.Depth);
            Assert.Equal(deepestDeadEnd, plan[plan.Boss].Depth);
        }
    }

    [Fact]
    public void Enemies_only_in_combat_rooms_and_stronger_when_deeper()
    {
        var plan = _generator.Generate(7, Settings with { LevelSpread = 0 });

        foreach (var room in plan.Rooms.Values)
        {
            if (room.Type != RoomType.Combat) Assert.Empty(room.Spawns);
            foreach (var spawn in room.Spawns)
                Assert.Equal(1 + room.Depth * 3, spawn.Level);
        }
    }

    [Fact]
    public void Later_expeditions_raise_enemy_levels_up_to_60()
    {
        var late = Settings with { ExpeditionNumber = 40, LevelSpread = 0 };

        var plan = _generator.Generate(3, late);

        Assert.All(plan.Rooms.Values.SelectMany(r => r.Spawns), s => Assert.True(s.Level is >= 1 and <= 60));
        Assert.Contains(plan.Rooms.Values.SelectMany(r => r.Spawns), s => s.Level == 60);
    }

    private static string Describe(FloorPlan plan) =>
        string.Join("|", plan.Rooms.Values.OrderBy(r => r.Cell.X).ThenBy(r => r.Cell.Y)
            .Select(r => $"{r.Cell}:{r.Template.Id}:{string.Join(",", r.Spawns.Select(s => s.Level))}"));
}
