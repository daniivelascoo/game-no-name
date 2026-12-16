namespace LaUltimaLlama.Domain.Dialogues;

/// <summary>
/// Recorre una conversación: frase a frase y, al final, las respuestas, que pueden saltar a otro diálogo.
/// Recuerda todos los diálogos por los que ha pasado para marcarlos como vistos.
/// </summary>
public sealed class DialogueRunner
{
    private readonly IReadOnlyDictionary<string, Dialogue> _all;
    private readonly List<string> _visited = [];
    private int _line;

    public DialogueRunner(IReadOnlyDictionary<string, Dialogue> all, string start)
    {
        _all = all;
        Current = Get(start);
        _visited.Add(start);
    }

    public Dialogue Current { get; private set; }
    public bool IsFinished { get; private set; }
    public IReadOnlyList<string> Visited => _visited;

    public DialogueLine Line => Current.Lines[_line];

    /// <summary>True en la última frase de un diálogo con respuestas: toca elegir.</summary>
    public bool IsChoosing => !IsFinished && _line == Current.Lines.Count - 1 && Current.Choices.Count > 0;

    /// <summary>Pasa a la siguiente frase. En la última frase sin respuestas, termina.</summary>
    public void Advance()
    {
        if (IsFinished || IsChoosing) return;
        if (_line < Current.Lines.Count - 1) _line++;
        else IsFinished = true;
    }

    public void Choose(int index)
    {
        if (!IsChoosing || index < 0 || index >= Current.Choices.Count) return;
        var next = Current.Choices[index].Next;
        if (next is null)
        {
            IsFinished = true;
            return;
        }
        Current = Get(next);
        _visited.Add(next);
        _line = 0;
    }

    private Dialogue Get(string id) =>
        _all.TryGetValue(id, out var d) ? d : throw new KeyNotFoundException($"No hay diálogo «{id}».");
}
