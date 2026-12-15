using LaUltimaLlama.Domain.Rooms;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Tests;

public class RoomTemplateTests
{
    private const string Header = "id: prueba\ntype: combat\n---\n";

    [Fact]
    public void All_forest_rooms_are_valid_and_varied()
    {
        var rooms = RoomContent.Forest;

        Assert.True(rooms.Count >= 10);
        Assert.Contains(rooms, r => r.Type == RoomType.Start);
        Assert.Contains(rooms, r => r.Type == RoomType.Boss);
        Assert.Contains(rooms, r => r.Type == RoomType.Treasure);
        Assert.Equal(rooms.Count, rooms.Select(r => r.Id).Distinct().Count());
    }

    [Fact]
    public void Forest_rooms_are_not_plain_rectangles()
    {
        foreach (var room in RoomContent.Forest)
        {
            var area = room.Width * room.Height;
            Assert.True(room.WalkableCount < area * 0.85, $"{room.Id} es casi un rectángulo lleno.");
        }
    }

    [Fact]
    public void Parses_shape_doors_and_markers()
    {
        var room = RoomTemplateParser.Parse(Header + "  ^^  \n......\n<.e..>\n<....>\n .,m. \n  vv  ");

        Assert.Equal(6, room.Width);
        Assert.Equal(6, room.Height);
        Assert.Equal(4, room.Doors.Count);
        Assert.Equal(TileKind.Void, room.At(new GridPos(0, 0)));
        Assert.Equal(TileKind.TallGrass, room.At(new GridPos(2, 4)));
        Assert.Equal(TileKind.Moss, room.At(new GridPos(3, 4)));
        Assert.Single(room.EnemySpawns);
        Assert.Equal(new GridPos(2, 1), room.Door(Direction.North).Entry);
    }

    [Fact]
    public void Door_must_be_on_the_edge()
    {
        Assert.Throws<FormatException>(() => RoomTemplateParser.Parse(Header + "....\n.^e.\n...."));
    }

    [Fact]
    public void Unreachable_floor_is_rejected()
    {
        Assert.Throws<FormatException>(() => RoomTemplateParser.Parse(Header + "<.e# ..\n<..# .."));
    }

    [Fact]
    public void Combat_room_needs_enemies()
    {
        Assert.Throws<FormatException>(() => RoomTemplateParser.Parse(Header + "<....>\n<....>"));
    }
}
