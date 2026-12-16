namespace LaUltimaLlama.Domain.Dialogues;

/// <summary>
/// Lee un diálogo en texto (<c>content/dialogues/*.dlg</c>). Cabecera «clave: valor» (id y, si se dispara solo,
/// trigger), una línea «---» y después una línea por frase y, al final, las respuestas:
/// <code>
/// narrador: DLG_INTRO_1        (quién habla: narrador, lumen, portador o el id de un PNJ)
/// lumen: DLG_LUMEN_2
/// > DLG_LUMEN_SI -> lumen_acepta   (respuesta que lleva a otro diálogo)
/// > DLG_LUMEN_ADIOS                (respuesta que termina)
/// </code>
/// </summary>
public static class DialogueParser
{
    public static Dialogue Parse(string text)
    {
        var lines = text.Replace("\r", "").Split('\n').Select(l => l.Trim()).ToList();
        var separator = lines.IndexOf("---");
        if (separator < 0) throw new FormatException("Falta la línea «---» entre la cabecera y las frases.");

        var header = lines[..separator].Where(l => l.Contains(':'))
            .ToDictionary(l => l[..l.IndexOf(':')].Trim(), l => l[(l.IndexOf(':') + 1)..].Trim());
        if (!header.TryGetValue("id", out var id) || id.Length == 0) throw new FormatException("Falta «id:».");

        var said = new List<DialogueLine>();
        var choices = new List<DialogueChoice>();
        foreach (var line in lines[(separator + 1)..].Where(l => l.Length > 0 && !l.StartsWith('#')))
        {
            if (line.StartsWith('>'))
            {
                var parts = line[1..].Split("->", 2, StringSplitOptions.TrimEntries);
                choices.Add(new DialogueChoice(parts[0], parts.Length > 1 ? parts[1] : null));
                continue;
            }
            if (choices.Count > 0) throw new FormatException($"En «{id}» las respuestas van al final.");
            var colon = line.IndexOf(':');
            if (colon < 0) throw new FormatException($"En «{id}» falta quién habla: «{line}».");
            said.Add(new DialogueLine(line[..colon].Trim(), line[(colon + 1)..].Trim()));
        }
        if (said.Count == 0) throw new FormatException($"El diálogo «{id}» no tiene frases.");
        return new Dialogue(id, header.GetValueOrDefault("trigger"), said, choices);
    }
}
