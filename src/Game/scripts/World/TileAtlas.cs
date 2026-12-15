using Godot;
using LaUltimaLlama.Domain.Rooms;

namespace LaUltimaLlama.Game.World;

/// <summary>Atlas de bloques del Bosque y el TileSet con colisiones para los bloques que no se pisan.</summary>
public static class TileAtlas
{
    public const int Size = 16;
    public const int GrassA = 0, GrassB = 1, GrassFlowers = 2, TallGrass = 3, Moss = 4, BurnedMoss = 5, Dirt = 6;
    public const int WaterA = 7, WaterB = 8, Rock = 9, Tree = 10, CanopyA = 11, CanopyB = 12;
    public const int RuneOff = 13, RuneOn = 14, ChestClosed = 15, ChestOpen = 16, Bramble = 17;
    public const int RimN = 18, RimS = 19, RimW = 20, RimE = 21;

    private static readonly int[] Blocking = [WaterA, WaterB, Rock, Tree, CanopyA, CanopyB, RuneOff, RuneOn, ChestClosed, ChestOpen, Bramble];

    private static Texture2D? _texture;
    public static Texture2D Texture => _texture ??= GD.Load<Texture2D>("res://art/tiles/bosque_atlas.png");

    /// <summary>TileSet con una capa de física: los muros están en la capa de colisión 1.</summary>
    public static TileSet Build()
    {
        var set = new TileSet { TileSize = new Vector2I(Size, Size) };
        set.AddPhysicsLayer();
        set.SetPhysicsLayerCollisionLayer(0, 1);
        set.SetPhysicsLayerCollisionMask(0, 0);
        var source = new TileSetAtlasSource { Texture = Texture, TextureRegionSize = new Vector2I(Size, Size) };
        set.AddSource(source, 0);
        var count = Texture.GetWidth() / Size;
        for (var i = 0; i < count; i++)
        {
            source.CreateTile(new Vector2I(i, 0));
            if (Array.IndexOf(Blocking, i) < 0) continue;
            var data = source.GetTileData(new Vector2I(i, 0), 0);
            data.AddCollisionPolygon(0);
            data.SetCollisionPolygonPoints(0, 0, [new(-8, -8), new(8, -8), new(8, 8), new(-8, 8)]);
        }
        return set;
    }

    /// <summary>Bloque de suelo para una casilla, con algo de variedad estable según la posición.</summary>
    public static int For(TileKind kind, int x, int y)
    {
        var h = (x * 73856093) ^ (y * 19349663);
        var pick = Math.Abs(h) % 10;
        return kind switch
        {
            TileKind.Floor => pick < 5 ? GrassA : pick < 9 ? GrassB : GrassFlowers,
            TileKind.TallGrass => TallGrass,
            TileKind.Moss => Moss,
            TileKind.Water => (x + y) % 2 == 0 ? WaterA : WaterB,
            TileKind.Rock => Rock,
            TileKind.Wall => Tree,
            TileKind.Door => Dirt,
            _ => pick < 5 ? CanopyA : CanopyB,
        };
    }
}
