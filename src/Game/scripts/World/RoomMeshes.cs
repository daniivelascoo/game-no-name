using Godot;
using LaUltimaLlama.Domain.Rooms;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Game.World;

/// <summary>
/// Escenario 3D de una sala del Bosque, a partir de sus casillas: suelo, bosque, árboles, rocas, agua, hierba alta,
/// runas, cofres y zarzas. Caras planas y colores por casilla, para que el filtro de pixel art no parezca plastilina.
/// Todo es determinista: la variación sale de la posición de cada casilla, no de números al azar.
/// </summary>
public static class RoomMeshes
{
    private static readonly Color GrassDark = new("27482A"), GrassLight = new("33592F");
    private static readonly Color[] Leaves = [new("1A4424"), new("1F4E2A"), new("255A31"), new("1C4827")];

    /// <summary>Número pseudoaleatorio estable en [0, 1) para una casilla y un canal.</summary>
    private static float Hash(int x, int y, int channel)
    {
        unchecked
        {
            var h = (uint)(x * 73856093) ^ (uint)(y * 19349663) ^ (uint)(channel * 83492791);
            h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15;
            return (h & 0xFFFFFF) / (float)0x1000000;
        }
    }

    public static void Build(Node3D root, RoomView room, int layer)
    {
        var t = room.Template;
        const int m = 14; // bosque de relleno hasta los bordes de la pantalla (solo visual)
        var floor = new SurfaceTool();
        floor.Begin(Mesh.PrimitiveType.Triangles);
        var water = new SurfaceTool();
        water.Begin(Mesh.PrimitiveType.Triangles);
        var trunks = new List<Transform3D>();
        var canopies = new List<(Transform3D, Color)>();
        var rocks = new List<(Transform3D, Color)>();
        var blades = new List<(Transform3D, Color)>();

        for (var y = -m; y < t.Height + m; y++)
        {
            for (var x = -m; x < t.Width + m; x++)
            {
                var p = new GridPos(x, y);
                var kind = room.KindAt(p);
                var h = Hash(x, y, 0);
                var color = kind switch
                {
                    TileKind.Moss => new Color("2E5A2C").Lerp(new Color("3A6A34"), h),
                    TileKind.Void or TileKind.Wall => new Color("142A16"),
                    TileKind.Door => new Color("4A3A26").Lerp(new Color("54422C"), h),
                    _ => GrassDark,
                };
                if (kind == TileKind.Water) Quad(water, x, y, -0.12f, new Color("1B4A6A"), null);
                else Quad(floor, x, y, 0, color, kind is TileKind.Floor or TileKind.TallGrass ? GrassLight : null);

                var cx = x + 0.5f + (Hash(x, y, 1) - 0.5f) * 0.4f;
                var cz = y + 0.5f + (Hash(x, y, 2) - 0.5f) * 0.4f;
                // Los árboles del borde sur son más bajos para no tapar al jugador desde la cámara.
                var south = y >= t.Height ? 0.45f : y >= t.Height - 3 ? 0.7f : 1f;
                switch (kind)
                {
                    case TileKind.Wall when !room.IsThicket(p):
                        Tree(trunks, canopies, cx, cz, (0.7f + Hash(x, y, 3) * 0.35f) * south, x, y);
                        break;
                    case TileKind.Wall or TileKind.Void:
                        if (Hash(x, y, 4) < 0.55f) Tree(trunks, canopies, cx, cz, (0.8f + Hash(x, y, 3) * 0.45f) * south, x, y);
                        else canopies.Add((At(cx, 0.9f * south, cz, 1.1f * south, Hash(x, y, 5)), Leaves[(int)(Hash(x, y, 6) * Leaves.Length)]));
                        break;
                    case TileKind.Rock:
                        rocks.Add((At(x + 0.5f, 0.25f, y + 0.5f, 0.55f + h * 0.2f, Hash(x, y, 5)), new Color("5D6460")));
                        rocks.Add((At(x + 0.5f, 0.45f, y + 0.5f, 0.45f + h * 0.15f, Hash(x, y, 6)).ScaledLocal(new Vector3(1, 0.35f, 1)), new Color("3F7A3A")));
                        break;
                    case TileKind.TallGrass:
                        for (var i = 0; i < 7; i++)
                            blades.Add((At(x + Hash(x, y, 10 + i), 0, y + Hash(x, y, 20 + i), 0.7f + Hash(x, y, 30 + i) * 0.6f, Hash(x, y, 40 + i)),
                                new Color("3D7A3A").Lerp(new Color("6AA050"), Hash(x, y, 50 + i))));
                        break;
                }
            }
        }

        floor.GenerateNormals();
        root.AddChild(new MeshInstance3D { Name = "Suelo", Mesh = floor.Commit(), Layers = (uint)layer, MaterialOverride = VertexColored(1f) });
        water.GenerateNormals();
        root.AddChild(new MeshInstance3D
        {
            Name = "Agua", Mesh = water.Commit(), Layers = (uint)layer,
            MaterialOverride = new StandardMaterial3D { VertexColorUseAsAlbedo = true, Metallic = 0.6f, Roughness = 0.08f },
        });
        AddInstances(root, "Troncos", new CylinderMesh { TopRadius = 0.1f, BottomRadius = 0.18f, Height = 1.1f, RadialSegments = 6, Rings = 0 },
            trunks.Select(tr => (tr, new Color("3A2A1C"))).ToList(), layer);
        AddInstances(root, "Copas", FlatIcosahedron(0.62f), canopies, layer);
        AddInstances(root, "Rocas", FlatIcosahedron(0.5f), rocks, layer);
        AddInstances(root, "Hierba", new PrismMesh { Size = new Vector3(0.08f, 0.45f, 0.08f) }, blades.Select(b => (b.Item1.Translated(new Vector3(0, 0.22f, 0)), b.Item2)).ToList(), layer);
        AddFireflies(root, room, layer);
    }

    /// <summary>Lo que cambia durante la partida: runas, cofres, zarzas y musgo quemado.</summary>
    public static void BuildDynamic(Node3D root, RoomView room, int layer)
    {
        foreach (var (rune, lit) in room.Runes)
        {
            var c = Center(rune);
            Add(root, new BoxMesh { Size = new Vector3(0.8f, 1.5f, 0.7f) }, c + new Vector3(0, 0.75f, 0), new StandardMaterial3D { AlbedoColor = new Color("6C706A"), Roughness = 1 }, layer);
            Add(root, new BoxMesh { Size = new Vector3(0.85f, 0.25f, 0.75f) }, c + new Vector3(0, 1.45f, 0), new StandardMaterial3D { AlbedoColor = new Color("3F7A3A"), Roughness = 1 }, layer);
            var face = lit
                ? new StandardMaterial3D { AlbedoColor = new Color("D8FF60"), EmissionEnabled = true, Emission = new Color("D8FF60"), EmissionEnergyMultiplier = 2.5f }
                : new StandardMaterial3D { AlbedoColor = new Color("2A3A40") };
            Add(root, new BoxMesh { Size = new Vector3(0.4f, 0.4f, 0.04f) }, c + new Vector3(0, 0.95f, 0.36f), face, layer);
            if (lit) root.AddChild(new OmniLight3D { Position = c + new Vector3(0, 1, 0.8f), LightColor = new Color("D8FF60"), OmniRange = 4, LightEnergy = 1.2f });
        }

        foreach (var chest in room.Template.Chests)
        {
            var c = Center(chest);
            var open = room.OpenChests.Contains(chest);
            var wood = new StandardMaterial3D { AlbedoColor = new Color("7A4A2A"), Roughness = 1 };
            Add(root, new BoxMesh { Size = new Vector3(0.8f, 0.45f, 0.55f) }, c + new Vector3(0, 0.22f, 0), wood, layer);
            var lid = Add(root, new BoxMesh { Size = new Vector3(0.82f, 0.2f, 0.57f) }, c + new Vector3(0, open ? 0.62f : 0.55f, open ? -0.25f : 0), wood, layer);
            if (open)
            {
                lid.RotationDegrees = new Vector3(-60, 0, 0);
                root.AddChild(new OmniLight3D { Position = c + new Vector3(0, 0.9f, 0), LightColor = new Color("FFD34D"), OmniRange = 3, LightEnergy = 1.2f });
            }
            Add(root, new BoxMesh { Size = new Vector3(0.12f, 0.15f, 0.04f) }, c + new Vector3(0, 0.38f, 0.29f),
                new StandardMaterial3D { AlbedoColor = new Color("FFC23C"), Metallic = 0.9f, Roughness = 0.2f }, layer);
        }

        if (room.Locked)
        {
            var thorn = new StandardMaterial3D { AlbedoColor = new Color("2A1E16"), Roughness = 1 };
            foreach (var door in room.Template.Doors.Where(d => room.UsedDoors.Contains(d.Direction)))
                foreach (var tile in door.Tiles)
                    for (var i = 0; i < 4; i++)
                    {
                        var spike = Add(root, new CylinderMesh { TopRadius = 0, BottomRadius = 0.12f, Height = 0.9f, RadialSegments = 5, Rings = 0 },
                            Center(tile) + new Vector3(Hash(tile.X, tile.Y, i) - 0.5f, 0.4f, Hash(tile.X, tile.Y, i + 9) - 0.5f) * new Vector3(0.7f, 1, 0.7f), thorn, layer);
                        spike.RotationDegrees = new Vector3((Hash(tile.X, tile.Y, i + 3) - 0.5f) * 50, 0, (Hash(tile.X, tile.Y, i + 5) - 0.5f) * 50);
                    }
        }

        var ash = new StandardMaterial3D { AlbedoColor = new Color("3A3020"), Roughness = 1 };
        foreach (var burned in room.BurnedMoss)
            Add(root, new BoxMesh { Size = new Vector3(1, 0.02f, 1) }, Center(burned) + new Vector3(0, 0.01f, 0), ash, layer);
    }

    // ---------------------------------------------------------------- piezas

    private static Vector3 Center(GridPos p) => new(p.X + 0.5f, 0, p.Y + 0.5f);

    private static void Tree(List<Transform3D> trunks, List<(Transform3D, Color)> canopies, float x, float z, float s, int cx, int cy)
    {
        trunks.Add(new Transform3D(Basis.Identity.Scaled(Vector3.One * s), new Vector3(x, 0.55f * s, z)));
        for (var i = 0; i < 3; i++)
        {
            var off = new Vector3(Hash(cx, cy, 60 + i) - 0.5f, 0, Hash(cx, cy, 70 + i) - 0.5f) * 0.6f * s;
            canopies.Add((At(x + off.X, (1.35f + i * 0.4f) * s, z + off.Z, (0.95f - i * 0.2f) * s, Hash(cx, cy, 80 + i)), Leaves[(int)(Hash(cx, cy, 90 + i) * Leaves.Length)]));
        }
    }

    private static Transform3D At(float x, float y, float z, float scale, float spin) =>
        new(new Basis(Vector3.Up, spin * Mathf.Tau).Scaled(Vector3.One * scale), new Vector3(x, y, z));

    /// <summary>Casilla de suelo. Con <paramref name="light"/>, cada esquina mezcla los dos tonos según su posición,
    /// así la hierba varía con suavidad y no sale a cuadros.</summary>
    private static void Quad(SurfaceTool st, int x, int y, float h, Color c, Color? light)
    {
        void V(int vx, int vy)
        {
            st.SetColor(light is { } l ? c.Lerp(l, Hash(vx, vy, 7) * 0.8f) : c);
            st.AddVertex(new Vector3(vx, h, vy));
        }
        V(x, y); V(x + 1, y); V(x + 1, y + 1);
        V(x, y); V(x + 1, y + 1); V(x, y + 1);
    }

    private static MeshInstance3D Add(Node3D root, Mesh mesh, Vector3 at, Material material, int layer)
    {
        var mi = new MeshInstance3D { Mesh = mesh, Position = at, MaterialOverride = material, Layers = (uint)layer };
        root.AddChild(mi);
        return mi;
    }

    private static StandardMaterial3D VertexColored(float roughness) => new() { VertexColorUseAsAlbedo = true, Roughness = roughness };

    private static void AddInstances(Node3D root, string name, Mesh mesh, List<(Transform3D Transform, Color Color)> items, int layer)
    {
        if (items.Count == 0) return;
        var mm = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseColors = true, Mesh = mesh, InstanceCount = items.Count };
        for (var i = 0; i < items.Count; i++)
        {
            mm.SetInstanceTransform(i, items[i].Transform);
            mm.SetInstanceColor(i, items[i].Color);
        }
        root.AddChild(new MultiMeshInstance3D { Name = name, Multimesh = mm, Layers = (uint)layer, MaterialOverride = VertexColored(1f) });
    }

    /// <summary>Icosaedro con caras planas (cada cara con su normal): la base del aspecto facetado, nada de plastilina.</summary>
    private static ArrayMesh FlatIcosahedron(float radius)
    {
        var t = (1 + Mathf.Sqrt(5)) / 2;
        Vector3[] v =
        [
            new(-1, t, 0), new(1, t, 0), new(-1, -t, 0), new(1, -t, 0), new(0, -1, t), new(0, 1, t),
            new(0, -1, -t), new(0, 1, -t), new(t, 0, -1), new(t, 0, 1), new(-t, 0, -1), new(-t, 0, 1),
        ];
        int[] f = [0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8,
            3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1];
        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);
        st.SetSmoothGroup(uint.MaxValue);
        for (var i = 0; i < f.Length; i += 3)
        {
            // Orden de vértices para que las caras miren hacia fuera en Godot.
            st.AddVertex(v[f[i]].Normalized() * radius);
            st.AddVertex(v[f[i + 2]].Normalized() * radius);
            st.AddVertex(v[f[i + 1]].Normalized() * radius);
        }
        st.GenerateNormals();
        return st.Commit();
    }

    private static void AddFireflies(Node3D root, RoomView room, int layer)
    {
        var b = room.Bounds;
        var size = b.Size / Hd2dView.TilePx;
        root.AddChild(new CpuParticles3D
        {
            Name = "Luciernagas", Layers = (uint)layer, Amount = 40, Lifetime = 6, Preprocess = 6,
            Position = Hd2dView.ToWorld(b.GetCenter(), 1.5f),
            EmissionShape = CpuParticles3D.EmissionShapeEnum.Box, EmissionBoxExtents = new Vector3(size.X / 2, 1, size.Y / 2),
            Gravity = Vector3.Zero, InitialVelocityMin = 0.05f, InitialVelocityMax = 0.25f, Spread = 180,
            Mesh = new QuadMesh
            {
                Size = new Vector2(0.08f, 0.08f),
                Material = new StandardMaterial3D
                {
                    ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, AlbedoColor = new Color("E8FF90"),
                    BillboardMode = BaseMaterial3D.BillboardModeEnum.Enabled,
                },
            },
        });
    }
}
