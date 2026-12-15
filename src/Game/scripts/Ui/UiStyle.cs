using Godot;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Game.Ui;

/// <summary>Letra pixel y colores comunes de la interfaz.</summary>
public static class UiStyle
{
    private static FontFile? _font;

    public static FontFile Font
    {
        get
        {
            if (_font is not null) return _font;
            _font = GD.Load<FontFile>("res://art/fonts/PressStart2P-Regular.ttf");
            _font.Antialiasing = TextServer.FontAntialiasing.None;
            _font.Hinting = TextServer.Hinting.None;
            _font.SubpixelPositioning = TextServer.SubpixelPositioning.Disabled;
            return _font;
        }
    }

    public static readonly Color Gold = new("F8B800");
    public static readonly Color Ink = new("FCFCFC");
    public static readonly Color Muted = new("B0A8BE");
    public static readonly Color Danger = new("FF4050");

    public static LabelSettings Text(int size = 8, Color? color = null, int outline = 4) => new()
    {
        Font = Font,
        FontSize = size,
        FontColor = color ?? Ink,
        OutlineSize = outline,
        OutlineColor = new Color(0.04f, 0.03f, 0.06f),
    };

    public static Label Label(string text, int size = 8, Color? color = null)
    {
        var label = new Label { Text = text, LabelSettings = Text(size, color) };
        label.TextureFilter = CanvasItem.TextureFilterEnum.Nearest;
        return label;
    }

    public static Color For(DamageType type) => type switch
    {
        DamageType.Slash => new("C8CCD6"),
        DamageType.Impact => new("E0A84A"),
        DamageType.Pierce => new("9AD0D8"),
        DamageType.Fire => new("F86020"),
        DamageType.Frost => new("8ED8EC"),
        DamageType.Lightning => new("FFE45C"),
        DamageType.Light => new("FFF6A0"),
        DamageType.Poison => new("8BC85A"),
        _ => Ink,
    };

    public static string Name(DamageType type) => type switch
    {
        DamageType.Slash => "Corte",
        DamageType.Impact => "Impacto",
        DamageType.Pierce => "Perforación",
        DamageType.Fire => "Fuego",
        DamageType.Frost => "Escarcha",
        DamageType.Lightning => "Rayo",
        DamageType.Light => "Luz",
        DamageType.Poison => "Veneno",
        _ => type.ToString(),
    };

    public static string Name(ComboKind combo) => combo switch
    {
        ComboKind.Electrocuted => "¡Electrocutado!",
        ComboKind.Frozen => "¡Congelado!",
        ComboKind.Shattered => "¡Hecho añicos!",
        ComboKind.Explosion => "¡Explosión!",
        ComboKind.Brittle => "¡Quebradizo!",
        ComboKind.Exposed => "¡Expuesto!",
        _ => combo.ToString(),
    };

    /// <summary>Estilo de la etiqueta de nivel según la forma: gris, dorada o roja.</summary>
    public static (Color Fill, Color Border, Color Text) Tier(int formIndex) => formIndex switch
    {
        0 => (new("24242C"), new("5A5A68"), new("E8E8F0")),
        1 => (new("33240C"), new("E0A84A"), new("F8D878")),
        _ => (new("3A0A12"), new("FF4050"), new("FFB0B4")),
    };
}
