using Godot;
using LaUltimaLlama.Domain.Players;
using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Rooms;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Game.Actors;
using LaUltimaLlama.Game.Combat;
using LaUltimaLlama.Game.World;

namespace LaUltimaLlama.Game.Ui;

/// <summary>Interfaz durante la partida. Se dibuja a la resolución interna (480×270) y se escala sin suavizado.</summary>
public partial class Hud : Control
{
    /// <summary>Color de la barra del recurso del Portador.</summary>
    public Color ResourceColor { get; set; } = new("FFD58A");

    private const float Slot = 20, SlotGap = 3, BarY = Screen.Height - Slot - 4;
    private static readonly string[] Keys = ["1", "2", "3", "4"];
    private Texture2D _full = null!, _half = null!, _empty = null!;
    private Label _banner = null!;
    private float _bannerTime;

    public RunState? Run { get; set; }
    public IContentCatalog? Content { get; set; }
    public EnemyNode? Boss { get; set; }
    public float SanctuaryHold { get; set; }
    public bool BigMap { get; set; }
    public string Hint { get; set; } = "";

    public override void _Ready()
    {
        SetAnchorsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        TextureFilter = TextureFilterEnum.Nearest;
        _full = GD.Load<Texture2D>("res://art/ui/heart_full.png");
        _half = GD.Load<Texture2D>("res://art/ui/heart_half.png");
        _empty = GD.Load<Texture2D>("res://art/ui/heart_empty.png");
        _banner = UiStyle.Label("", 8, UiStyle.Ink);
        _banner.HorizontalAlignment = HorizontalAlignment.Center;
        _banner.Size = new Vector2(Screen.Width, 12);
        _banner.Position = new Vector2(0, 44);
        AddChild(_banner);
    }

    public void ShowBanner(string text)
    {
        _banner.Text = text;
        _bannerTime = 2.2f;
    }

    public override void _Process(double delta)
    {
        _bannerTime -= (float)delta;
        _banner.Modulate = new Color(1, 1, 1, Math.Clamp(_bannerTime, 0, 1));
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (Run is null || Content is null) return;
        var font = UiStyle.Font;
        var player = Run.Player;

        for (var i = 0; i < player.MaxHalfHearts / 2; i++)
        {
            var left = player.HalfHearts - i * 2;
            DrawTexture(left >= 2 ? _full : left == 1 ? _half : _empty, new Vector2(6 + i * 9, 6));
        }
        // Barra del recurso del Portador. La Corrupción de Hollow al máximo se pone roja y parpadea.
        DrawRect(new Rect2(6, 15, 52, 4), new Color(0.04f, 0.03f, 0.06f));
        var overloaded = player.Resource is CorruptionMeter { IsOverloaded: true };
        var barColor = overloaded ? ((int)(Time.GetTicksMsec() / 150) % 2 == 0 ? UiStyle.Danger : ResourceColor) : ResourceColor;
        DrawRect(new Rect2(7, 16, 50 * player.Resource.Ratio, 2), barColor);
        for (var i = 0; i < player.MaxDashCharges && player.MaxDashCharges > 1; i++)
            DrawRect(new Rect2(60 + i * 4, 15, 3, 4), i < player.DashCharges ? ResourceColor : new Color(0.2f, 0.18f, 0.24f));
        if (player.HasWard) DrawRect(new Rect2(6, 4, 2, 2), new Color("FF9A3A"));

        DrawToolbar();

        DrawMinimap();
        if (Boss is { } boss && !boss.Model.IsDefeated) DrawBossBar(boss);

        if (SanctuaryHold > 0)
        {
            DrawString(font, new Vector2(168, Screen.Height - 56), Loc.T("HUD_TO_SANCTUARY"), HorizontalAlignment.Left, -1, 8, UiStyle.Gold);
            DrawRect(new Rect2(168, Screen.Height - 52, 144, 3), new Color(0.04f, 0.03f, 0.06f));
            DrawRect(new Rect2(168, Screen.Height - 52, 144 * SanctuaryHold, 3), UiStyle.Gold);
        }
        if (Hint.Length > 0)
            DrawString(font, new Vector2(Screen.Width / 2 - Hint.Length * 4, Screen.Height - 38), Hint, HorizontalAlignment.Left, -1, 8, UiStyle.Ink);
    }

    // ---------------------------------------------------------------- barra de herramientas

    /// <summary>Hueco <paramref name="index"/> de la barra: 0 es el básico (clic) y 1-4 las habilidades.</summary>
    private static Rect2 ToolbarSlot(int index)
    {
        var width = 5 * Slot + 4 * SlotGap + 4; // separación extra tras el básico
        var x = (Screen.Width - width) / 2 + index * (Slot + SlotGap) + (index > 0 ? 4 : 0);
        return new Rect2(x, BarY, Slot, Slot);
    }

    /// <summary>
    /// Barra compacta abajo en el centro (GDD §10): básico con clic y habilidades 1-4. Cada hueco muestra el icono,
    /// la tecla y la recarga en barrido; el nombre solo aparece al pasar el ratón por encima.
    /// </summary>
    private void DrawToolbar()
    {
        var run = Run!;
        string? tooltip = null;
        var mouse = GetLocalMousePosition();
        for (var i = 0; i < 5; i++)
        {
            var id = i == 0 ? run.Basic : run.Loadout.Active[i - 1];
            var rect = ToolbarSlot(i);
            DrawSlot(rect, id, i == 0 ? null : Keys[i - 1]);
            if (id is { } hovered && rect.HasPoint(mouse)) tooltip = Content!.GetAttack(hovered).Name;
        }
        if (tooltip is not null) DrawTooltip(tooltip, ToolbarSlot(0).Position.Y - 4);
    }

    private void DrawSlot(Rect2 rect, AttackId? id, string? key)
    {
        var dark = new Color(0.05f, 0.04f, 0.07f, 0.9f);
        DrawRect(rect.Grow(1), new Color(0.02f, 0.02f, 0.03f, 0.9f));
        DrawRect(rect, dark);
        if (id is not { } attackId)
        {
            DrawRect(rect, new Color(0.25f, 0.22f, 0.3f), false, 1);
            if (key is not null) DrawKey(rect, key, UiStyle.Muted);
            return;
        }

        var attack = Content!.GetAttack(attackId);
        var player = Run!.Player;
        var cooldown = Math.Clamp(player.CooldownLeft(attackId) / (float)Math.Max(0.01, attack.Cooldown.TotalSeconds), 0, 1);
        var affordable = player.Resource.CanAfford(attack.Cost);
        var ready = cooldown <= 0 && affordable;

        DrawRect(rect, UiStyle.For(attack.Type), false, 1);
        if (Fx.Icon(attackId.Value) is { } icon)
            DrawTexture(icon, rect.Position + (rect.Size - icon.GetSize()) / 2, ready ? Colors.White : new Color(0.55f, 0.55f, 0.6f));
        if (cooldown > 0)
        {
            // Barrido de recarga: la parte oscura baja a medida que se recupera.
            var h = MathF.Ceiling((rect.Size.Y - 2) * cooldown);
            DrawRect(new Rect2(rect.Position + new Vector2(1, 1), new Vector2(rect.Size.X - 2, h)), new Color(0, 0, 0, 0.6f));
        }
        else if (!affordable)
        {
            DrawRect(new Rect2(rect.Position + new Vector2(1, rect.Size.Y - 3), new Vector2(rect.Size.X - 2, 2)), new Color("5A94F0"));
        }
        if (key is not null) DrawKey(rect, key, ready ? UiStyle.Gold : UiStyle.Muted);
        else DrawMouse(rect.Position + new Vector2(-3, -4), left: true);
    }

    /// <summary>Tecla en una pastilla pequeña sobre la esquina superior izquierda del hueco.</summary>
    private void DrawKey(Rect2 rect, string key, Color color)
    {
        var at = rect.Position + new Vector2(-3, -4);
        DrawRect(new Rect2(at, new Vector2(9, 9)), new Color(0.02f, 0.02f, 0.03f));
        DrawString(UiStyle.Font, at + new Vector2(1, 8), key, HorizontalAlignment.Left, -1, 8, color);
    }

    private void DrawTooltip(string text, float bottom)
    {
        var width = text.Length * 8 + 6;
        var at = new Vector2((Screen.Width - width) / 2, bottom - 12);
        DrawRect(new Rect2(at, new Vector2(width, 12)), new Color(0.03f, 0.02f, 0.05f, 0.92f));
        DrawRect(new Rect2(at, new Vector2(width, 12)), UiStyle.Gold, false, 1);
        DrawString(UiStyle.Font, at + new Vector2(3, 10), text, HorizontalAlignment.Left, -1, 8, UiStyle.Ink);
    }

    /// <summary>Icono de ratón de 7×9 px con el botón izquierdo iluminado.</summary>
    private void DrawMouse(Vector2 at, bool left)
    {
        DrawRect(new Rect2(at, new Vector2(9, 11)), new Color(0.02f, 0.02f, 0.03f));
        at += new Vector2(1, 1);
        var body = new Color("D8D0C0");
        DrawRect(new Rect2(at + new Vector2(0, 1), new Vector2(7, 8)), body);
        DrawRect(new Rect2(at + new Vector2(1, 0), new Vector2(5, 1)), body);
        DrawRect(new Rect2(at + new Vector2(left ? 1 : 4, 1), new Vector2(2, 3)), UiStyle.Gold);
        DrawRect(new Rect2(at + new Vector2(3, 1), new Vector2(1, 3)), new Color(0.06f, 0.05f, 0.08f));
    }

    private void DrawMinimap()
    {
        var run = Run!;
        var cell = BigMap ? 14f : 7f;
        var gap = BigMap ? 3f : 2f;
        var known = run.Known.ToList();
        var center = BigMap ? Screen.Center : new Vector2(Screen.Width - 40, 26);
        if (BigMap) DrawRect(new Rect2(Screen.Center - new Vector2(152, 80), new Vector2(304, 160)), new Color(0.03f, 0.03f, 0.05f, 0.9f));
        foreach (var c in known)
        {
            var offset = new Vector2(c.X - run.Current.X, c.Y - run.Current.Y) * (cell + gap);
            var pos = center + offset - new Vector2(cell / 2, cell / 2);
            if (!BigMap && (MathF.Abs(offset.X) > 36 || MathF.Abs(offset.Y) > 20)) continue;
            var visited = run.Visited.Contains(c);
            var room = run.Plan[c];
            var color = c == run.Current ? UiStyle.Gold
                : !visited ? new Color(0.25f, 0.25f, 0.3f, 0.8f)
                : run.IsCleared(c) ? new Color(0.55f, 0.6f, 0.55f) : new Color(0.75f, 0.35f, 0.3f);
            DrawRect(new Rect2(pos, new Vector2(cell, cell * 0.7f)), color);
            if (room.Type == RoomType.Boss && (visited || known.Contains(c)))
                DrawRect(new Rect2(pos + new Vector2(cell / 2 - 1, cell * 0.35f - 1), new Vector2(2, 2)), UiStyle.Danger);
            if (room.Type == RoomType.Treasure)
                DrawRect(new Rect2(pos + new Vector2(cell / 2 - 1, cell * 0.35f - 1), new Vector2(2, 2)), UiStyle.Gold);
        }
    }

    private void DrawBossBar(EnemyNode boss)
    {
        var font = UiStyle.Font;
        var x = (Screen.Width - 240) / 2f;
        var y = 22f;
        DrawString(font, new Vector2(x, y - 2), Loc.T(boss.Model.Name), HorizontalAlignment.Left, -1, 8, UiStyle.Ink);
        DrawRect(new Rect2(x - 1, y + 1, 242, 7), new Color(0.04f, 0.03f, 0.06f));
        DrawRect(new Rect2(x, y + 2, 240f * boss.Model.Health / boss.Model.MaxHealth, 5), new Color("E0303C"));
        DrawLine(new Vector2(x + 80, y + 2), new Vector2(x + 80, y + 7), new Color(0.04f, 0.03f, 0.06f));
        DrawLine(new Vector2(x + 160, y + 2), new Vector2(x + 160, y + 7), new Color(0.04f, 0.03f, 0.06f));
    }
}
