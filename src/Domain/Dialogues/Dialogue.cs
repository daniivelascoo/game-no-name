namespace LaUltimaLlama.Domain.Dialogues;

/// <summary>Quién habla: el narrador (sin nombre), Lumen, el Portador elegido o un PNJ por su id.</summary>
public sealed record DialogueLine(string Speaker, string Text)
{
    public const string Narrator = "narrador", Lumen = "lumen", Bearer = "portador";
}

/// <summary>Respuesta que puede elegir el jugador. <see cref="Next"/> es el diálogo que sigue (null: termina).</summary>
public sealed record DialogueChoice(string Text, string? Next);

/// <summary>
/// Una conversación (GDD §13). Los textos son claves de traducción. <see cref="Trigger"/> dice en qué momento
/// de la partida se dispara; cada diálogo se ve una sola vez y se recuerda en el guardado.
/// </summary>
public sealed record Dialogue(string Id, string? Trigger, IReadOnlyList<DialogueLine> Lines, IReadOnlyList<DialogueChoice> Choices);
