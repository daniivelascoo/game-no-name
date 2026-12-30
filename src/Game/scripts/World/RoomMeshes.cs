using Godot;
using LaUltimaLlama.Domain.Rooms;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Game.Render3D;

namespace LaUltimaLlama.Game.World;

/// <summary>
/// Escenario 3D realista de una sala del Bosque (D-046), a partir de sus casillas: suelo con relieve y caminos,
/// árboles, rocas, hierba, helechos, setas, cristales del Vacío, agua con reflejo planar, runas, cofres y zarzas.
/// Las piezas salen de tools/modelos3d/escenario.py y se repiten con MultiMesh. Todo es determinista: la variación
/// sale de la posición de cada casilla, no de números al azar.
/// </summary>
public static class RoomMeshes
{
    public const float WaterHeight = -0.1f;
    private const int Margin = 14; // bosque de relleno hasta los bordes de la pantalla (solo visual)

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

    /// <summary>Construye la sala. Devuelve true si tiene agua (necesita reflejo planar).</summary>
    public static bool Build(Node3D root, RoomView room, uint layer)
    {
        var t = room.Template;
        var ground = Ground(); var bed = Ground();
        // Qué hay en cada esquina del suelo: r camino, g musgo vivo, b humedad (junto al agua).
        var paint = new Dictionary<(int, int), Color>();
        void Paint(int x, int y, Color c)
        {
            foreach (var corner in new[] { (x, y), (x + 1, y), (x, y + 1), (x + 1, y + 1) })
                paint[corner] = paint.TryGetValue(corner, out var old) ? new Color(Mathf.Max(old.R, c.R), Mathf.Max(old.G, c.G), Mathf.Max(old.B, c.B)) : c;
        }
        var tiles = new List<(int X, int Y)>();
        var water = new SurfaceTool();
        water.Begin(Mesh.PrimitiveType.Triangles);
        var props = new Dictionary<string, List<Transform3D>>();
        void Put(string id, float x, float z, float scale, float spin, float y = 0)
        {
            if (!props.TryGetValue(id, out var list)) props[id] = list = [];
            list.Add(new Transform3D(new Basis(Vector3.Up, spin * Mathf.Tau).Scaled(Vector3.One * scale), new Vector3(x, y, z)));
        }
        var hasWater = false;

        for (var y = -Margin; y < t.Height + Margin; y++)
        {
            for (var x = -Margin; x < t.Width + Margin; x++)
            {
                var p = new GridPos(x, y);
                var kind = room.KindAt(p);
                var h = Hash(x, y, 0);
                var cx = x + 0.5f + (Hash(x, y, 1) - 0.5f) * 0.5f;
                var cz = y + 0.5f + (Hash(x, y, 2) - 0.5f) * 0.5f;
                // Lo del borde sur es más bajo para no tapar al jugador desde la cámara.
                var south = y >= t.Height ? 0.5f : y >= t.Height - 3 ? 0.7f : 1f;

                switch (kind)
                {
                    case TileKind.Water:
                        hasWater = true;
                        Tile(bed, x, y, -0.35f);
                        Tile(water, x, y, WaterHeight, flat: true);
                        for (var dy = -1; dy <= 1; dy++)
                            for (var dx = -1; dx <= 1; dx++) Paint(x + dx, y + dy, new Color(0, 0, 1));
                        continue;
                    case TileKind.Door:
                        Paint(x, y, new Color(1, 0, 0));
                        tiles.Add((x, y));
                        continue;
                    case TileKind.Moss:
                        Paint(x, y, new Color(0, 1, 0));
                        tiles.Add((x, y));
                        if (h < 0.12f) Put("setas", cx, cz, 0.8f + h, Hash(x, y, 3));
                        continue;
                }
                // Caminos de tierra: de cada puerta al centro de la sala, más anchos en el centro.
                if (kind is TileKind.Floor or TileKind.TallGrass)
                {
                    var path = Paths(t).Select(seg => SegmentDistance(new Vector2(x + 0.5f, y + 0.5f), seg.A, seg.B)).DefaultIfEmpty(99).Min();
                    if (path < 2f) Paint(x, y, new Color(Mathf.Clamp(1.4f - path * 0.6f, 0, 1), 0, 0));
                }
                tiles.Add((x, y));

                switch (kind)
                {
                    case TileKind.Wall or TileKind.Void:
                        var thicket = kind == TileKind.Wall && room.IsThicket(p);
                        var r = Hash(x, y, 4);
                        // Bosque espeso: árboles en casi todas las casillas, con rocas, ruinas y algún árbol muerto.
                        // Dentro de la sala los árboles son más bajos: el bosque alto queda en el borde.
                        var inside = x >= 0 && y >= 0 && x < t.Width && y < t.Height;
                        var size = (inside ? 0.5f : 0.65f) + Hash(x, y, 3) * 0.3f;
                        if (r < 0.42f || thicket) Put($"arbol_{1 + (int)(Hash(x, y, 5) * 3)}", cx, cz, size * south, Hash(x, y, 6));
                        else if (r < 0.58f) Put($"roca_{1 + (int)(Hash(x, y, 5) * 3)}", cx, cz, 0.9f + Hash(x, y, 3) * 0.6f, Hash(x, y, 6));
                        else if (r < 0.61f) Put($"ruina_{1 + (int)(Hash(x, y, 5) * 2)}", cx, cz, south, Hash(x, y, 6));
                        else if (r < 0.63f) Put("arbol_muerto", cx, cz, south, Hash(x, y, 6));
                        else if (r < 0.75f) Put($"helecho_{1 + (int)(Hash(x, y, 5) * 2)}", cx, cz, 1.2f, Hash(x, y, 6));
                        else if (r < 0.8f) Put("tocon", cx, cz, 1, Hash(x, y, 6));
                        break;
                    case TileKind.Rock:
                        Put($"roca_{1 + (int)(Hash(x, y, 5) * 3)}", x + 0.5f, y + 0.5f, 0.7f + h * 0.3f, Hash(x, y, 6));
                        break;
                    case TileKind.TallGrass:
                        Put($"hierba_{1 + (int)(Hash(x, y, 5) * 2)}", cx, cz, 1.1f + h * 0.4f, Hash(x, y, 6));
                        if (h < 0.25f) Put($"helecho_{1 + (int)(Hash(x, y, 7) * 2)}", x + Hash(x, y, 8), y + Hash(x, y, 9), 0.6f, Hash(x, y, 10));
                        break;
                    case TileKind.Floor:
                        if (h > 0.9f) Put($"hierba_{1 + (int)(Hash(x, y, 5) * 2)}", cx, cz, 0.6f, Hash(x, y, 6));
                        else if (h > 0.885f) Put("setas", cx, cz, 0.6f, Hash(x, y, 6));
                        else if (h < 0.006f && t.Type != RoomType.Start) Put("cristales_1", cx, cz, 0.7f, Hash(x, y, 6));
                        break;
                }
            }
        }

        foreach (var (x, y) in tiles) Tile(ground, x, y, 0, colors: paint);
        AddGround(root, ground, layer);
        AddBed(root, bed, layer);
        if (hasWater)
        {
            water.GenerateNormals();
            root.AddChild(new MeshInstance3D
            {
                Name = "Agua", Mesh = water.Commit(), Layers = PlanarReflection.WaterLayer,
                MaterialOverride = new ShaderMaterial { Shader = GD.Load<Shader>("res://shaders/water.gdshader") },
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            });
        }
        if (t.Id.StartsWith("santuario")) Put("cabana", t.Width / 2f, -2.6f, 1, 0);
        foreach (var (id, list) in props) AddProps(root, id, list, layer);
        AddFireflies(root, room, layer);
        return hasWater;
    }

    /// <summary>Pone en el agua el reflejo que pinta la cámara reflejada.</summary>
    public static void SetReflection(Node3D root, Texture2D reflection)
    {
        if (root.GetNodeOrNull<MeshInstance3D>("Agua")?.MaterialOverride is ShaderMaterial m)
        {
            m.SetShaderParameter("reflection_tex", reflection);
            m.SetShaderParameter("ripple_tex", MaterialLibrary.Tex("water", "normal"));
        }
    }

    /// <summary>Lo que cambia durante la partida: runas, cofres, zarzas y musgo quemado.</summary>
    public static void BuildDynamic(Node3D root, RoomView room, uint layer)
    {
        foreach (var (rune, lit) in room.Runes)
        {
            var stone = Prop(root, "piedra_runica", Center(rune), 0, layer);
            var names = ModelLibrary.Surfaces("piedra_runica");
            for (var s = 0; s < names.Length; s++)
                if (names[s] == "rune") stone.SetSurfaceOverrideMaterial(s, MaterialLibrary.Rune(lit));
            if (lit) root.AddChild(new OmniLight3D { Position = Center(rune) + new Vector3(0, 1.2f, 0.6f), LightColor = new Color("3CE0FF"), OmniRange = 4.5f, LightEnergy = 1.6f, LightVolumetricFogEnergy = 2f });
        }

        foreach (var chest in room.Template.Chests)
        {
            var c = Center(chest);
            var open = room.OpenChests.Contains(chest);
            Prop(root, "cofre", c, 0, layer);
            var lid = Prop(root, "cofre_tapa", c + new Vector3(0, 0.5f, open ? 0.25f : 0), 0, layer);
            if (open)
            {
                lid.RotationDegrees = new Vector3(-70, 0, 0);
                root.AddChild(new OmniLight3D { Position = c + new Vector3(0, 1, 0), LightColor = new Color("FFD34D"), OmniRange = 3.5f, LightEnergy = 1.6f, LightVolumetricFogEnergy = 1.5f });
            }
        }

        if (room.Locked)
        {
            var thorn = MaterialLibrary.For("bark", scenery: true);
            foreach (var door in room.Template.Doors.Where(d => room.UsedDoors.Contains(d.Direction)))
                foreach (var tile in door.Tiles)
                    for (var i = 0; i < 5; i++)
                    {
                        var spike = new MeshInstance3D
                        {
                            Mesh = new CylinderMesh { TopRadius = 0, BottomRadius = 0.09f, Height = 1.1f, RadialSegments = 6, Rings = 1 },
                            MaterialOverride = thorn, Layers = layer,
                            Position = Center(tile) + new Vector3(Hash(tile.X, tile.Y, i) - 0.5f, 0.45f, Hash(tile.X, tile.Y, i + 9) - 0.5f) * new Vector3(0.8f, 1, 0.8f),
                            RotationDegrees = new Vector3((Hash(tile.X, tile.Y, i + 3) - 0.5f) * 60, 0, (Hash(tile.X, tile.Y, i + 5) - 0.5f) * 60),
                        };
                        root.AddChild(spike);
                    }
        }

        // Musgo quemado: ceniza y brasas que aún brillan.
        var ash = MaterialLibrary.For("ground_dirt__1a1410", scenery: true);
        foreach (var burned in room.BurnedMoss)
            root.AddChild(new MeshInstance3D { Mesh = new BoxMesh { Size = new Vector3(1, 0.03f, 1) }, MaterialOverride = ash, Position = Center(burned) + new Vector3(0, 0.01f, 0), Layers = layer });
    }

    private static IEnumerable<(Vector2 A, Vector2 B)> Paths(RoomTemplate t)
    {
        var center = new Vector2(t.Width / 2f, t.Height / 2f);
        foreach (var door in t.Doors) yield return (new Vector2(door.Entry.X + 0.5f, door.Entry.Y + 0.5f), center);
        if (t.PlayerStart is { } p) yield return (new Vector2(p.X + 0.5f, p.Y + 0.5f), center);
    }

    private static float SegmentDistance(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        var k = ab.LengthSquared() < 1e-6f ? 0 : Mathf.Clamp((p - a).Dot(ab) / ab.LengthSquared(), 0, 1);
        return p.DistanceTo(a + ab * k);
    }

    // ---------------------------------------------------------------- piezas

    private static Vector3 Center(GridPos p) => new(p.X + 0.5f, 0, p.Y + 0.5f);

    private static MeshInstance3D Prop(Node3D root, string id, Vector3 at, float spin, uint layer)
    {
        var mi = new MeshInstance3D { Mesh = ModelLibrary.Prop(id), Position = at, Layers = layer, RotationDegrees = new Vector3(0, spin, 0) };
        root.AddChild(mi);
        return mi;
    }

    private static void AddProps(Node3D root, string id, List<Transform3D> items, uint layer)
    {
        var mm = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, Mesh = ModelLibrary.Prop(id), InstanceCount = items.Count };
        for (var i = 0; i < items.Count; i++) mm.SetInstanceTransform(i, items[i]);
        root.AddChild(new MultiMeshInstance3D { Name = id, Multimesh = mm, Layers = layer, CastShadow = GeometryInstance3D.ShadowCastingSetting.On });
    }

    private static SurfaceTool Ground()
    {
        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);
        return st;
    }

    /// <summary>Casilla de suelo con un relieve suave (la misma altura en las esquinas compartidas).</summary>
    private static void Tile(SurfaceTool st, int x, int y, float h, bool flat = false, Dictionary<(int, int), Color>? colors = null)
    {
        float H(int vx, int vy) => flat ? h : h + (Hash(vx, vy, 11) - 0.5f) * 0.12f;
        void V(int vx, int vy)
        {
            if (colors is not null) st.SetColor(colors.GetValueOrDefault((vx, vy), Colors.Black));
            st.AddVertex(new Vector3(vx, H(vx, vy), vy));
        }
        V(x, y); V(x + 1, y); V(x + 1, y + 1);
        V(x, y); V(x + 1, y + 1); V(x, y + 1);
    }

    private static void AddGround(Node3D root, SurfaceTool st, uint layer)
    {
        st.GenerateNormals();
        var m = new ShaderMaterial { Shader = GD.Load<Shader>("res://shaders/ground.gdshader") };
        foreach (var (param, set) in new[] { ("moss", "ground_moss"), ("dirt", "ground_dirt"), ("lush", "moss") })
        {
            m.SetShaderParameter($"{param}_albedo", MaterialLibrary.Tex(set, "albedo"));
            m.SetShaderParameter($"{param}_normal", MaterialLibrary.Tex(set, "normal"));
        }
        root.AddChild(new MeshInstance3D { Name = "Suelo", Mesh = st.Commit(), Layers = layer, MaterialOverride = m });
    }

    private static void AddBed(Node3D root, SurfaceTool st, uint layer)
    {
        st.GenerateNormals();
        var mesh = st.Commit();
        if (mesh.GetSurfaceCount() == 0) return;
        var mat = (ShaderMaterial)MaterialLibrary.For("stone", scenery: true).Duplicate();
        mat.SetShaderParameter("wetness", 0.8f);
        root.AddChild(new MeshInstance3D { Name = "Lecho", Mesh = mesh, Layers = layer, MaterialOverride = mat });
    }

    private static void AddFireflies(Node3D root, RoomView room, uint layer)
    {
        var b = room.Bounds;
        var size = b.Size / World3DView.TilePx;
        root.AddChild(new CpuParticles3D
        {
            Name = "Luciernagas", Layers = layer, Amount = 50, Lifetime = 6, Preprocess = 6,
            Position = World3DView.ToWorld(b.GetCenter(), 1.5f),
            EmissionShape = CpuParticles3D.EmissionShapeEnum.Box, EmissionBoxExtents = new Vector3(size.X / 2, 1.2f, size.Y / 2),
            Gravity = Vector3.Zero, InitialVelocityMin = 0.05f, InitialVelocityMax = 0.25f, Spread = 180,
            Mesh = new SphereMesh
            {
                Radius = 0.035f, Height = 0.07f, RadialSegments = 6, Rings = 3,
                Material = new StandardMaterial3D
                {
                    ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, AlbedoColor = new Color("D8FF90"),
                    EmissionEnabled = true, Emission = new Color("D8FF90"), EmissionEnergyMultiplier = 4,
                },
            },
        });
    }
}
