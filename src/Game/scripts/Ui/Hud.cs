using Godot;
using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Rooms;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Game.Actors;
using LaUltimaLlama.Game.Combat;
using LaUltimaLlama.Game.World;

namespace LaUltimaLlama.Game.Ui;

/// <summary>Interfaz durante la partida. Se dibuja a la resolución interna (384×216) y se escala sin suavizado.</summary>
public partial class Hud : Control
{
    private static readonly string[] Keys = ["", "", "Q", "R"];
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
        _banner.Size = new Vector2(384, 12);
        _banner.Position = new Vector2(0, 30);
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
        DrawRect(new Rect2(6, 15, 52, 4), new Color(0.04f, 0.03f, 0.06f));
        DrawRect(new Rect2(7, 16, 50 * player.Light / player.MaxLight, 2), new Color("FFD58A"));

        for (var slot = 0; slot < 4; slot++)
        {
            var x = 6 + slot * 94;
            var y = 216 - 18;
            DrawRect(new Rect2(x, y, 90, 13), new Color(0.06f, 0.05f, 0.08f, 0.85f));
            if (Run.Loadout.Active[slot] is not { } id) continue;
            var attack = Content.GetAttack(id);
            DrawRect(new Rect2(x, y, 3, 13), UiStyle.For(attack.Type));
            var cooldown = player.CooldownLeft(id) / (float)Math.Max(0.01, attack.Cooldown.TotalSeconds);
            var usable = player.Light >= attack.Cost && cooldown <= 0;
            if (slot < 2) DrawMouse(new Vector2(x + 7, y + 2), left: slot == 0);
            else DrawString(font, new Vector2(x + 6, y + 10), Keys[slot], HorizontalAlignment.Left, -1, 8, UiStyle.Gold);
            DrawString(font, new Vector2(x + 18, y + 10), AttackVisuals.For(id).Short, HorizontalAlignment.Left, -1, 8,
                usable ? UiStyle.Ink : UiStyle.Muted);
            if (cooldown > 0) DrawRect(new Rect2(x + 3, y + 11, 87 * cooldown, 2), UiStyle.Muted);
        }

        DrawMinimap();
        if (Boss is { } boss && !boss.Model.IsDefeated) DrawBossBar(boss);

        if (SanctuaryHold > 0)
        {
            DrawString(font, new Vector2(120, 170), "Al Santuario...", HorizontalAlignment.Left, -1, 8, UiStyle.Gold);
            DrawRect(new Rect2(120, 174, 144, 3), new Color(0.04f, 0.03f, 0.06f));
            DrawRect(new Rect2(120, 174, 144 * SanctuaryHold, 3), UiStyle.Gold);
        }
        if (Hint.Length > 0)
            DrawString(font, new Vector2(192 - Hint.Length * 4, 186), Hint, HorizontalAlignment.Left, -1, 8, UiStyle.Ink);
    }

    /// <summary>Icono de ratón de 6×9 px con el botón del ataque iluminado.</summary>
    private void DrawMouse(Vector2 at, bool left)
    {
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
        var center = BigMap ? new Vector2(192, 100) : new Vector2(384 - 40, 26);
        if (BigMap) DrawRect(new Rect2(40, 20, 304, 160), new Color(0.03f, 0.03f, 0.05f, 0.9f));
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
        var x = 72f;
        var y = 216 - 34f;
        DrawString(font, new Vector2(x, y - 2), boss.Model.Name, HorizontalAlignment.Left, -1, 8, UiStyle.Ink);
        DrawRect(new Rect2(x - 1, y + 1, 242, 7), new Color(0.04f, 0.03f, 0.06f));
        DrawRect(new Rect2(x, y + 2, 240f * boss.Model.Health / boss.Model.MaxHealth, 5), new Color("E0303C"));
        DrawLine(new Vector2(x + 80, y + 2), new Vector2(x + 80, y + 7), new Color(0.04f, 0.03f, 0.06f));
        DrawLine(new Vector2(x + 160, y + 2), new Vector2(x + 160, y + 7), new Color(0.04f, 0.03f, 0.06f));
    }
}
