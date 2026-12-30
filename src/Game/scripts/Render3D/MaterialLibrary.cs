using Godot;

namespace LaUltimaLlama.Game.Render3D;

/// <summary>
/// Materiales PBR del juego a partir del nombre que traen los modelos de Blender (tools/modelos3d):
/// «textura[__rrggbb][__emit][__cut]». La textura es un juego de art/pbr (albedo, normal, rugosidad); el color
/// recolorea su detalle; «emit» la hace brillar (bloom) y «cut» recorta por transparencia (hojas).
/// Todos usan el mismo sombreador con desgaste procedural (shaders/weathered_pbr.gdshader).
/// </summary>
public static class MaterialLibrary
{
    private static readonly Dictionary<string, Material> Cache = [];
    private static Shader? _shader, _cutShader;

    // Metal y brillo de cada juego de texturas, y cuánto musgo acumula en el escenario.
    private static readonly Dictionary<string, (float Metallic, float Rough, float Moss)> Surface = new()
    {
        ["steel"] = (0.95f, 0.9f, 0), ["gold"] = (1f, 0.8f, 0), ["crystal"] = (0.1f, 0.6f, 0),
        ["stone"] = (0, 1, 0.75f), ["bark"] = (0, 1, 0.55f), ["wood"] = (0, 1, 0.35f), ["chitin"] = (0.2f, 0.7f, 0),
        ["bone"] = (0, 1, 0.2f), ["water"] = (0, 0.2f, 0),
    };

    /// <summary>Material del juego para un nombre de material de modelo; en el escenario, con musgo.</summary>
    public static Material For(string name, bool scenery = false)
    {
        var key = $"{name}|{scenery}";
        if (Cache.TryGetValue(key, out var cached)) return cached;
        _shader ??= GD.Load<Shader>("res://shaders/weathered_pbr.gdshader");
        _cutShader ??= GD.Load<Shader>("res://shaders/weathered_pbr_cut.gdshader");

        var parts = name.Split("__");
        var texture = parts[0].Split('.')[0];
        if (!ResourceLoader.Exists($"res://art/pbr/{texture}_albedo.png")) texture = texture == "rune" ? "stone" : "cloth";
        var color = parts.Skip(1).FirstOrDefault(p => p.Length == 6 && p.All(Uri.IsHexDigit));
        var emit = parts.Contains("emit");
        var cut = parts.Contains("cut");
        var (metallic, rough, moss) = Surface.GetValueOrDefault(texture, (0f, 1f, 0f));

        var m = new ShaderMaterial { Shader = cut ? _cutShader : _shader };
        m.SetShaderParameter("albedo_tex", Tex(texture, "albedo"));
        m.SetShaderParameter("normal_tex", Tex(texture, "normal"));
        m.SetShaderParameter("rough_tex", Tex(texture, "rough"));
        m.SetShaderParameter("moss_tex", Tex("moss", "albedo"));
        m.SetShaderParameter("moss_normal_tex", Tex("moss", "normal"));
        m.SetShaderParameter("metallic", metallic);
        m.SetShaderParameter("roughness_scale", rough);
        m.SetShaderParameter("world_space", scenery);
        m.SetShaderParameter("uv_scale", scenery ? 0.5f : 1.6f);
        m.SetShaderParameter("moss_amount", scenery ? moss : 0f);
        m.SetShaderParameter("grime_amount", scenery ? 0.45f : 0.15f);
        m.SetShaderParameter("alpha_cut", cut);
        m.SetShaderParameter("rim", scenery ? 0f : 1f);
        m.SetShaderParameter("tint_gain", scenery ? 2.2f : 3.2f);
        m.SetShaderParameter("reveal_hero", scenery);
        if (color is not null)
        {
            m.SetShaderParameter("tint", new Color($"#{color}"));
            m.SetShaderParameter("tint_amount", emit ? 1f : 0.85f);
        }
        if (emit)
        {
            var glow = color is not null ? new Color($"#{color}") : new Color("C8A0FF");
            m.SetShaderParameter("emission_color", glow);
            m.SetShaderParameter("emission_energy", 2.2f);
        }
        if (cut) m.SetShaderParameter("normal_strength", 0.4f);
        return Cache[key] = m;
    }

    /// <summary>Material de la cara rúnica de una piedra: encendida (brilla) o apagada.</summary>
    public static Material Rune(bool lit) => For(lit ? "crystal__3ce0ff__emit" : "stone__2a2a34", true);

    public static Texture2D Tex(string set, string map) => GD.Load<Texture2D>($"res://art/pbr/{set}_{map}.png");

    /// <summary>Cambia los materiales de todas las mallas de una escena importada por los del juego.</summary>
    public static void Apply(Node root, bool scenery)
    {
        foreach (var mesh in All<MeshInstance3D>(root))
        {
            if (mesh.Mesh is null) continue;
            for (var s = 0; s < mesh.Mesh.GetSurfaceCount(); s++)
            {
                var original = mesh.Mesh.SurfaceGetMaterial(s);
                var name = original?.ResourceName ?? "";
                if (name.Length == 0 && original is BaseMaterial3D) name = "cloth";
                mesh.SetSurfaceOverrideMaterial(s, For(name.Length == 0 ? "cloth" : name, scenery));
            }
        }
    }

    public static IEnumerable<T> All<T>(Node root) where T : Node
    {
        if (root is T t) yield return t;
        foreach (var child in root.GetChildren())
            foreach (var x in All<T>(child)) yield return x;
    }
}
