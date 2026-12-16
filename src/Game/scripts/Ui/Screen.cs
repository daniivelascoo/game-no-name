using Godot;

namespace LaUltimaLlama.Game.Ui;

/// <summary>
/// Resolución interna del juego (GDD §14): 480×270, ampliada con escala entera. Las pantallas de menú se diseñan
/// en un panel de 384×216 centrado (<see cref="Panel"/>) y oscurecen toda la pantalla (<see cref="FullFromPanel"/>).
/// </summary>
public static class Screen
{
    public const int Width = 480, Height = 270;
    public const int PanelWidth = 384, PanelHeight = 216;

    public static Vector2 Size => new(Width, Height);
    public static Vector2 Center => Size / 2;

    /// <summary>Esquina del panel de menús dentro de la pantalla.</summary>
    public static Vector2 Panel => new((Width - PanelWidth) / 2, (Height - PanelHeight) / 2);

    /// <summary>La pantalla completa en coordenadas del panel (para fondos que la cubren entera).</summary>
    public static Rect2 FullFromPanel => new(-Panel, Size);
}
