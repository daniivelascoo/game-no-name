using Godot;
using LaUltimaLlama.Domain.Dialogues;
using LaUltimaLlama.Game.Boot;
using LaUltimaLlama.Game.World;

namespace LaUltimaLlama.Game.Ui;

/// <summary>
/// Caja de diálogo en la parte de abajo (GDD §13). El texto aparece letra a letra; E, clic o el botón de
/// interactuar lo completan o pasan a la siguiente frase. En las respuestas, W/S (o el ratón) eligen y E confirma.
/// </summary>
public partial class DialogueOverlay(DialogueRunner runner, string bearerName, Texture2D? bearerPortrait) : Overlay
{
    private const float LettersPerSecond = 45, BoxY = 146, BoxHeight = 66, TextX = 50, LineHeight = 11;
    private const int CharsPerLine = 40;
    private float _shown;
    private float _t;
    private int _choice;
    private DialogueLine? _lastLine;

    public event Action<IReadOnlyList<string>>? Finished;

    private string FullText => Loc.T(runner.Line.Text);

    public override void _Process(double delta)
    {
        base._Process(delta);
        var dt = (float)delta;
        _t += dt;
        if (!ReferenceEquals(_lastLine, runner.Line))
        {
            _lastLine = runner.Line;
            _shown = 0;
            _choice = 0;
        }
        _shown = Math.Min(FullText.Length, _shown + dt * LettersPerSecond);
        var typing = _shown < FullText.Length;

        if (runner.IsChoosing && !typing)
        {
            var count = runner.Current.Choices.Count;
            if (Input.IsActionJustPressed(InputSetup.Up)) _choice = (_choice + count - 1) % count;
            if (Input.IsActionJustPressed(InputSetup.Down)) _choice = (_choice + 1) % count;
        }
        if (Input.IsActionJustPressed(InputSetup.Interact) || Input.IsActionJustPressed(InputSetup.Basic)) Next(typing);
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left }) return;
        if (runner.IsChoosing && _shown >= FullText.Length)
            for (var i = 0; i < runner.Current.Choices.Count; i++)
                if (ChoiceRect(i).HasPoint(GetLocalMousePosition())) _choice = i;
        Next(_shown < FullText.Length);
    }

    private void Next(bool typing)
    {
        if (typing)
        {
            _shown = FullText.Length;
            return;
        }
        if (runner.IsChoosing) runner.Choose(_choice);
        else runner.Advance();
        _shown = 0;
        if (runner.IsFinished) Finished?.Invoke(runner.Visited);
    }

    private Rect2 ChoiceRect(int i) => new(TextX - 4, BoxY - 14 - (runner.Current.Choices.Count - i) * 13, 250, 12);

    public override void _Draw()
    {
        // Sin oscurecer toda la pantalla: la escena sigue a la vista detrás de la caja.
        DrawRect(new Rect2(4, BoxY, 376, BoxHeight), new Color(0.03f, 0.02f, 0.05f, 0.94f));
        DrawRect(new Rect2(4, BoxY, 376, BoxHeight), new Color("4A3A26"), false, 1);
        var line = runner.Line;
        DrawSpeaker(line.Speaker);

        var full = FullText;
        var text = full[..Math.Min((int)_shown, full.Length)];
        var y = BoxY + 24;
        foreach (var row in Wrap(text, CharsPerLine).Take(4))
        {
            Text(row, TextX, y, line.Speaker == DialogueLine.Narrator ? UiStyle.Muted : UiStyle.Ink);
            y += LineHeight;
        }

        if (_shown < full.Length) return;
        if (runner.IsChoosing)
        {
            for (var i = 0; i < runner.Current.Choices.Count; i++)
            {
                var r = ChoiceRect(i);
                DrawRect(r, i == _choice ? new Color("33240C") : new Color(0.05f, 0.04f, 0.07f, 0.94f));
                if (i == _choice) DrawRect(r, UiStyle.Gold, false, 1);
                Text(Loc.T(runner.Current.Choices[i].Text), r.Position.X + 4, r.Position.Y + 9, i == _choice ? UiStyle.Gold : UiStyle.Ink);
            }
        }
        else if ((int)(_t * 2) % 2 == 0)
        {
            var label = Loc.T("DIALOGUE_CONTINUE");
            Text(label, 376 - label.Length * 8, BoxY + BoxHeight - 5, UiStyle.Muted);
        }
    }

    private void DrawSpeaker(string speaker)
    {
        var portrait = new Rect2(10, BoxY + 8, 34, 34);
        switch (speaker)
        {
            case DialogueLine.Lumen:
                // Lumen es una chispa de luz fría que late (D-040).
                var pulse = 1 + MathF.Sin(_t * 5) * 0.15f;
                var c = portrait.GetCenter();
                DrawCircle(c, 12 * pulse, new Color("8AD0FF") with { A = 0.18f });
                DrawCircle(c, 7 * pulse, new Color("B8E8FF") with { A = 0.5f });
                DrawCircle(c, 3.5f, new Color("F0FAFF"));
                Text(Loc.T("SPEAKER_LUMEN"), TextX, BoxY + 12, new Color("8AD0FF"));
                break;
            case DialogueLine.Bearer:
                if (bearerPortrait is not null)
                {
                    var size = bearerPortrait.GetSize();
                    var scale = Math.Min(portrait.Size.X / size.X, portrait.Size.Y / size.Y);
                    var drawn = size * scale;
                    DrawTextureRect(bearerPortrait, new Rect2(portrait.GetCenter() - drawn / 2, drawn), false);
                }
                Text(bearerName, TextX, BoxY + 12, UiStyle.Gold);
                break;
            case DialogueLine.Narrator:
                break;
            default:
                Text(Loc.T($"SPEAKER_{speaker.ToUpperInvariant()}"), TextX, BoxY + 12, UiStyle.Gold);
                break;
        }
    }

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
