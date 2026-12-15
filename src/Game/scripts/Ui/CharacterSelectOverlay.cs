using Godot;
using LaUltimaLlama.Domain.Characters;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Game.Boot;
using LaUltimaLlama.Game.World;

namespace LaUltimaLlama.Game.Ui;

/// <summary>
/// «Elige a tu Portador», al empezar y tras cada muerte. A/D, el ratón o el mando recorren las fichas;
/// E o clic eligen. Los Portadores aún no implementados se ven pero no se pueden elegir.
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
        foreach (var c in characters) _portraits[c.Id] = Fx.Sprite(c.Id.Value);
        _selected = Math.Max(0, characters.ToList().FindIndex(c => c.IsAvailable));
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
        var c = characters[_selected];
        if (c.IsAvailable) Chosen?.Invoke(c.Id);
        else Status = $"{c.Name} llegará más adelante.";
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(0, 0, 384, 216), new Color(0.03f, 0.02f, 0.04f, 0.96f));
        Centered("Elige a tu Portador", 18, UiStyle.Gold);
        Centered(seed == 0 ? "Semilla nueva" : $"Semilla {seed}", 31, UiStyle.Muted);

        for (var i = 0; i < characters.Count; i++) DrawCard(i);

        var c = characters[_selected];
        Text($"{c.Name} · {c.Title}", 14, 146, UiStyle.Gold);
        Text($"{Role(c.Role)} · {c.ResourceName}", 14, 158, UiStyle.Muted);
        var y = 172f;
        foreach (var line in Wrap(c.PassiveText, 44)) { Text(line, 14, y, UiStyle.Ink); y += 11; }
        if (Busy) Centered(Status, 208, UiStyle.Muted);
        else if (c.IsAvailable) Centered("[E] Empezar expedición", 208, UiStyle.Gold);
        else Centered(Status.Length > 0 ? Status : "Próximamente", 208, UiStyle.Muted);
    }

    private void DrawCard(int i)
    {
        var c = characters[i];
        var r = Card(i);
        var selected = i == _selected;
        DrawRect(r, selected ? new Color("33240C") : new Color(0.07f, 0.06f, 0.09f));
        DrawRect(r, selected ? UiStyle.Gold : new Color(0.25f, 0.22f, 0.3f), false, 1);

        var tex = _portraits[c.Id];
        var bob = selected && c.IsAvailable ? MathF.Round(MathF.Sin(_t * 4)) : 0;
        var size = new Vector2(tex.GetWidth(), tex.GetHeight()) * 2;
        var at = new Vector2(r.Position.X + (r.Size.X - size.X) / 2, r.Position.Y + 8 + bob);
        DrawTextureRect(tex, new Rect2(at, size), false, c.IsAvailable ? Colors.White : new Color(0.25f, 0.25f, 0.3f));
        if (!c.IsAvailable) DrawLock(new Vector2(r.Position.X + r.Size.X / 2, r.Position.Y + 26));

        var nameX = r.Position.X + (r.Size.X - c.Name.Length * 8) / 2;
        Text(c.Name, nameX, r.Position.Y + 60, c.IsAvailable ? UiStyle.Ink : UiStyle.Muted);
        for (var d = 0; d < 3; d++)
        {
            var dot = new Rect2(r.Position.X + r.Size.X / 2 - 10 + d * 8, r.Position.Y + 70, 5, 5);
            DrawRect(dot, d < c.Difficulty ? (c.IsAvailable ? UiStyle.Gold : UiStyle.Muted) : new Color(0.2f, 0.18f, 0.24f));
        }
    }

    private void DrawLock(Vector2 c)
    {
        var ink = new Color("D8D0C0");
        DrawRect(new Rect2(c.X - 5, c.Y - 1, 10, 8), ink);
        DrawRect(new Rect2(c.X - 4, c.Y - 6, 2, 5), ink);
        DrawRect(new Rect2(c.X + 2, c.Y - 6, 2, 5), ink);
        DrawRect(new Rect2(c.X - 3, c.Y - 7, 6, 1), ink);
        DrawRect(new Rect2(c.X - 1, c.Y + 2, 2, 3), new Color(0.07f, 0.06f, 0.09f));
    }

    private static string Role(CharacterRole role) => role switch
    {
        CharacterRole.Balanced => "Equilibrado",
        CharacterRole.Defender => "Defensa y contraataque",
        CharacterRole.Elementalist => "Hechicero elemental",
        CharacterRole.Assassin => "Asesina y movilidad",
        CharacterRole.Support => "Apoyo y trampas",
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
