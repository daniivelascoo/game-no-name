using Godot;
using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Application.UseCases;
using LaUltimaLlama.Domain.Loadouts;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Game.Boot;
using LaUltimaLlama.Game.Combat;

namespace LaUltimaLlama.Game.Ui;

/// <summary>Panel a pantalla completa con fondo oscuro. Base de las pantallas de muerte, victoria y la Mesa.</summary>
public abstract partial class Overlay : Control
{
    public override void _Ready()
    {
        // Las pantallas se diseñan en un panel de 384×216 centrado en la pantalla de 480×270.
        Position = Screen.Panel;
        Size = new Vector2(Screen.PanelWidth, Screen.PanelHeight);
        TextureFilter = TextureFilterEnum.Nearest;
    }

    protected void Text(string text, float x, float y, Color color, int size = 8) =>
        DrawString(UiStyle.Font, new Vector2(x, y), text, HorizontalAlignment.Left, -1, size, color);

    protected void Centered(string text, float y, Color color, int size = 8) =>
        Text(text, 192 - text.Length * size / 2f, y, color, size);

    public override void _Process(double delta) => QueueRedraw();
}

/// <summary>
/// Menú de muerte: dos opciones, las dos de pago. «Misma semilla» repite el mismo mapa desde cero;
/// «Nueva semilla» genera otro. Se elige con W/S, el ratón o el mando y se confirma con E o clic.
/// </summary>
public abstract partial class PaymentOverlay(Price price, int seed, bool alreadyPaid) : Overlay
{
    private const float OptionX = 52, OptionWidth = 280, OptionHeight = 15;
    private int _option;

    /// <summary>Se pide pagar y continuar; el argumento indica si se quiere una semilla nueva.</summary>
    public event Action<bool>? PayRequested;
    public string Status { get; set; } = "";
    public bool Busy { get; set; }

    /// <summary>Altura de la primera opción; cada pantalla la coloca donde le cabe.</summary>
    protected abstract float OptionsY { get; }

    private string[] Options =>
    [
        seed == 0 ? Loc.T("DEATH_START_NEW") : Loc.T("DEATH_RETRY", seed),
        Loc.T("DEATH_REROLL"),
    ];

    private Rect2 OptionRect(int i) => new(OptionX, OptionsY + i * (OptionHeight + 4), OptionWidth, OptionHeight);

    public override void _Process(double delta)
    {
        base._Process(delta);
        if (Busy) return;
        if (Input.IsActionJustPressed(InputSetup.Up) || Input.IsActionJustPressed(InputSetup.Down)) _option = 1 - _option;
        if (Input.IsActionJustPressed(InputSetup.Interact)) PayRequested?.Invoke(_option == 1);
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (Busy) return;
        for (var i = 0; i < 2; i++)
        {
            if (!OptionRect(i).HasPoint(GetLocalMousePosition())) continue;
            _option = i;
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left }) PayRequested?.Invoke(i == 1);
        }
    }

    protected void DrawOptions()
    {
        var cost = alreadyPaid ? Loc.T("PAY_ALREADY") : price.Display;
        for (var i = 0; i < 2; i++)
        {
            var r = OptionRect(i);
            var selected = i == _option;
            DrawRect(r, selected ? UiStyle.Gold : new Color(0.08f, 0.06f, 0.1f));
            DrawRect(r, UiStyle.Gold, false, 1);
            Text(Options[i], r.Position.X + 6, r.Position.Y + 11, selected ? new Color(0.04f, 0.03f, 0.06f) : UiStyle.Ink);
        }
        var y = OptionsY + 2 * (OptionHeight + 4) + 9;
        Centered(Busy ? Status : Loc.T("PAY_REKINDLE", cost), y, Busy ? UiStyle.Muted : UiStyle.Gold);
        if (!Busy && Status.Length > 0) Centered(Status, y + 12, UiStyle.Danger);
    }
}

/// <summary>Al abrir el juego con la llama apagada: el mismo menú de muerte, sin el resumen.</summary>
public partial class RekindleOverlay(Price price, int seed) : PaymentOverlay(price, seed, alreadyPaid: false)
{
    protected override float OptionsY => 110;

    public override void _Draw()
    {
        DrawRect(Screen.FullFromPanel, new Color(0.03f, 0.02f, 0.04f, 0.95f));
        Centered(Loc.T("FLAME_OUT"), 60, UiStyle.Ink);
        Centered(Loc.T("FLAME_KEEP"), 82, UiStyle.Muted);
        DrawOptions();
    }
}

/// <summary>«Tu farol se ha apagado»: resumen, pista y el menú para volver a empezar.</summary>
public partial class DeathOverlay(DeathScreen screen, string hint)
    : PaymentOverlay(screen.ExpeditionPrice, screen.Seed, screen.HasUnusedTicket)
{
    protected override float OptionsY => 146;

    public override void _Draw()
    {
        DrawRect(Screen.FullFromPanel, new Color(0.03f, 0.02f, 0.04f, 0.92f));
        var s = screen.Summary;
        Centered(Loc.T("DEATH_TITLE"), 22, UiStyle.Ink);
        Centered(Loc.T("DEATH_ROOM", s.Room, s.ExpeditionNumber), 36, UiStyle.Muted);
        Text(Loc.T("DEATH_TIME", s.Duration.ToString("mm\\:ss")), 40, 58, UiStyle.Ink);
        Text(Loc.T("DEATH_ENEMIES", s.EnemiesDefeated), 40, 70, UiStyle.Ink);
        Text(Loc.T("DEATH_ROOMS", s.RoomsCleared), 220, 58, UiStyle.Ink);
        Text(Loc.T("DEATH_GUARDS", s.GuardsBroken), 220, 70, UiStyle.Ink);
        Text(Loc.T("DEATH_KILLED_BY"), 40, 92, UiStyle.Danger);
        Text(Loc.T("DEATH_KILLER", Loc.T(s.KilledBy), s.KillerLevel), 40, 104, UiStyle.Ink);
        if (hint.Length > 0) Text(Loc.T(hint), 40, 116, new Color("B8F818"));
        Centered(Loc.T("DEATH_KEEP"), 136, UiStyle.Muted);
        DrawOptions();
    }
}

/// <summary>Pantalla al derrotar al Custodio del mundo.</summary>
public partial class VictoryOverlay : Overlay
{
    public event Action? Continue;

    public override void _Process(double delta)
    {
        base._Process(delta);
        if (Input.IsActionJustPressed(InputSetup.Interact)) Continue?.Invoke();
    }

    public override void _Draw()
    {
        DrawRect(Screen.FullFromPanel, new Color(0.06f, 0.05f, 0.02f, 0.9f));
        Centered(Loc.T("VICTORY_FRAGMENT"), 80, UiStyle.Gold);
        Centered(Loc.T("VICTORY_BOSS_REST"), 100, UiStyle.Ink);
        Centered(Loc.T("VICTORY_END", Loc.T("WORLD_BOSQUE")), 130, UiStyle.Muted);
        Centered(Loc.T("VICTORY_CONTINUE"), 170, UiStyle.Ink);
    }
}

/// <summary>
/// Mesa de Ataques jugable: 1-4 eligen hueco, W/S recorren la lista, E equipa y Esc cierra.
/// Las reglas y los avisos vienen del caso de uso EquipAttack.
/// </summary>
public partial class LoadoutOverlay(EquipAttack equip, IContentCatalog content, Loadout loadout, IReadOnlySet<AttackId> learned, WorldId world) : Overlay
{
    private static readonly string[] Slots = ["1", "2", "3", "4"];
    private readonly List<AttackId> _all = learned.OrderBy(id => content.GetAttack(id).Type).ThenBy(id => content.GetAttack(id).Name).ToList();
    private int _slot;
    private int _cursor;
    private string _message = "";

    public event Action? Closed;

    public override void _Process(double delta)
    {
        base._Process(delta);
        for (var i = 0; i < 4; i++)
            if (Input.IsKeyPressed(Key.Key1 + i)) _slot = i;
        if (Input.IsActionJustPressed(InputSetup.Up)) _cursor = (_cursor + _all.Count - 1) % _all.Count;
        if (Input.IsActionJustPressed(InputSetup.Down)) _cursor = (_cursor + 1) % _all.Count;
        if (Input.IsActionJustPressed(InputSetup.Left)) _slot = (_slot + 3) % 4;
        if (Input.IsActionJustPressed(InputSetup.Right)) _slot = (_slot + 1) % 4;
        if (Input.IsActionJustPressed(InputSetup.Interact))
        {
            var result = equip.Execute(loadout, _slot, _all[_cursor], learned, world);
            _message = result.IsSuccess ? "" : Loc.T(result.Error ?? "");
        }
        if (Input.IsActionJustPressed(InputSetup.Back) || Input.IsActionJustPressed(InputSetup.Lantern)) Closed?.Invoke();
    }

    private static IEnumerable<string> Wrap(string text, int width)
    {
        var line = "";
        foreach (var word in text.Split(' '))
        {
            if (line.Length + word.Length + 1 > width && line.Length > 0)
            {
                yield return line;
                line = "  " + word;
            }
            else line = line.Length == 0 ? word : line + " " + word;
        }
        if (line.Length > 0) yield return line;
    }

    public override void _Draw()
    {
        DrawRect(Screen.FullFromPanel, new Color(0.05f, 0.03f, 0.02f, 0.95f));
        Text(Loc.T("MESA_TITLE"), 12, 18, UiStyle.Gold);
        Text(Loc.T("MESA_HELP"), 12, 30, UiStyle.Muted);
        var view = equip.Describe(loadout, world);
        for (var i = 0; i < 4; i++)
        {
            var y = 44 + i * 18;
            var selected = i == _slot;
            // Los nombres caben en los cuatro idiomas (hasta 19 letras); el color de la barra es el tipo de daño.
            DrawRect(new Rect2(8, y, 180, 15), selected ? new Color("33240C") : new Color(0.08f, 0.07f, 0.1f));
            if (selected) DrawRect(new Rect2(8, y, 180, 15), UiStyle.Gold, false, 1);
            Text(Slots[i], 13, y + 11, UiStyle.Gold);
            if (view.Active[i] is { } id)
            {
                var a = content.GetAttack(id);
                DrawRect(new Rect2(24, y + 3, 3, 9), UiStyle.For(a.Type));
                Text(AttackVisuals.Name(id), 31, y + 11, UiStyle.Ink);
            }
        }
        for (var i = 0; i < _all.Count; i++)
        {
            var a = content.GetAttack(_all[i]);
            var y = 44 + i * 13;
            var equipped = loadout.Active.Contains(_all[i]);
            if (i == _cursor) DrawRect(new Rect2(194, y - 1, 184, 12), new Color(0.2f, 0.16f, 0.08f));
            DrawRect(new Rect2(196, y + 1, 3, 8), UiStyle.For(a.Type));
            Text(AttackVisuals.Name(_all[i]), 203, y + 9, equipped ? UiStyle.Gold : UiStyle.Ink);
        }
        if (_all.Count > 0)
        {
            var type = content.GetAttack(_all[_cursor]).Type;
            Text(UiStyle.Name(type), 203, 44 + _all.Count * 13 + 9, UiStyle.For(type));
        }
        var advice = view.Advice.Count == 0 ? [Loc.T("MESA_ALL_COVERED")] : view.Advice.Select(x => "! " + Loc.T(x.Message)).ToArray();
        var color = view.Advice.Count == 0 ? new Color("B8F818") : new Color("F8D878");
        var lineY = 162f;
        foreach (var line in advice.SelectMany(a => Wrap(a, 46)))
        {
            Text(line, 10, lineY, color);
            lineY += 11;
        }
        if (_message.Length > 0) Text(_message, 10, 206, UiStyle.Danger);
    }
}
