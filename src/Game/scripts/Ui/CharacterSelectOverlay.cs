using Godot;
using LaUltimaLlama.Domain.Characters;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Game.Boot;
using LaUltimaLlama.Game.World;

namespace LaUltimaLlama.Game.Ui;

/// <summary>
/// «Elige a tu Portador», al empezar y tras cada muerte. A/D, el ratón o el mando recorren las fichas;
/// E o clic eligen. Los cinco están disponibles desde el principio (D-016).
/// </summary>
public partial class CharacterSelectOverlay(IReadOnlyList<CharacterClass> characters, int seed) : Overlay
{
    private const float CardWidth = 68, CardHeight = 88, CardGap = 4, CardsY = 40;
    private readonly Dictionary<CharacterClassId, Texture2D> _portraits = [];
    private int _selected;
    private float _t;

    public event Action<CharacterClassId>? Chosen;
    public bool Busy { get; set; }
    public string Status { get; set; } = "";

    public override void _Ready()
    {
        base._Ready();
        foreach (var c in characters) _portraits[c.Id] = GD.Load<Texture2D>($"res://art/heroes/{c.Id.Value}.png");
    }

    private static float StartX(int count) => (384 - (count * CardWidth + (count - 1) * CardGap)) / 2;

    private Rect2 Card(int i) => new(StartX(characters.Count) + i * (CardWidth + CardGap), CardsY, CardWidth, CardHeight);

    public override void _Process(double delta)
    {
        base._Process(delta);
        _t += (float)delta;
        if (Busy) return;
        if (Input.IsActionJustPressed(InputSetup.Left)) _selected = (_selected + characters.Count - 1) % characters.Count;
        if (Input.IsActionJustPressed(InputSetup.Right)) _selected = (_selected + 1) % characters.Count;
        if (Input.IsActionJustPressed(InputSetup.Interact)) TryChoose();
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (Busy) return;
        for (var i = 0; i < characters.Count; i++)
        {
            if (!Card(i).HasPoint(GetLocalMousePosition())) continue;
            _selected = i;
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left }) TryChoose();
        }
    }

    private void TryChoose()
    {
        Chosen?.Invoke(characters[_selected].Id);
    }

    public override void _Draw()
    {
        DrawRect(Screen.FullFromPanel, new Color(0.03f, 0.02f, 0.04f, 0.96f));
        Centered(Loc.T("SELECT_TITLE"), 18, UiStyle.Gold);
        Centered(seed == 0 ? Loc.T("SELECT_SEED_NEW") : Loc.T("SELECT_SEED", seed), 31, UiStyle.Muted);

        for (var i = 0; i < characters.Count; i++) DrawCard(i);

        var c = characters[_selected];
        Text($"{c.Name} · {c.Title}", 14, 146, UiStyle.Gold);
        Text($"{Role(c.Role)} · {Loc.T(c.ResourceName)}", 14, 158, UiStyle.Muted);
        var y = 172f;
        foreach (var line in Wrap(Loc.T(c.PassiveText), 44)) { Text(line, 14, y, UiStyle.Ink); y += 11; }
        Centered(Busy ? Status : Loc.T("SELECT_START"), 208, Busy ? UiStyle.Muted : UiStyle.Gold);
    }

    private void DrawCard(int i)
    {
        var c = characters[i];
        var r = Card(i);
        var selected = i == _selected;
        DrawRect(r, selected ? new Color("33240C") : new Color(0.07f, 0.06f, 0.09f));
        DrawRect(r, selected ? UiStyle.Gold : new Color(0.25f, 0.22f, 0.3f), false, 1);

        var tex = _portraits[c.Id];
        var bob = selected ? MathF.Round(MathF.Sin(_t * 4)) : 0;
        var size = new Vector2(tex.GetWidth(), tex.GetHeight()) * 2;
        var at = new Vector2(r.Position.X + (r.Size.X - size.X) / 2, r.Position.Y + 8 + bob);
        DrawTextureRect(tex, new Rect2(at, size), false);

        var nameX = r.Position.X + (r.Size.X - c.Name.Length * 8) / 2;
        Text(c.Name, nameX, r.Position.Y + 60, UiStyle.Ink);
        for (var d = 0; d < 3; d++)
        {
            var dot = new Rect2(r.Position.X + r.Size.X / 2 - 10 + d * 8, r.Position.Y + 70, 5, 5);
            DrawRect(dot, d < c.Difficulty ? UiStyle.Gold : new Color(0.2f, 0.18f, 0.24f));
        }
    }

    private static string Role(CharacterRole role) => role switch
    {
        CharacterRole.Tank => Loc.T("ROLE_TANK"),
        CharacterRole.Control => Loc.T("ROLE_CONTROL"),
        CharacterRole.AreaMage => Loc.T("ROLE_AREAMAGE"),
        CharacterRole.Archer => Loc.T("ROLE_ARCHER"),
        CharacterRole.Support => Loc.T("ROLE_SUPPORT"),
        _ => "",
    };

    private static IEnumerable<string> Wrap(string text, int width)
    {
        var line = "";
        foreach (var word in text.Split(' '))
        {
            if (line.Length + word.Length + 1 > width && line.Length > 0)
            {
                yield return line;
                line = word;
            }
            else line = line.Length == 0 ? word : $"{line} {word}";
        }
        if (line.Length > 0) yield return line;
    }
}
