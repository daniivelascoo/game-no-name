using System.Text.RegularExpressions;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Infrastructure.Content;

namespace LaUltimaLlama.Application.Tests;

/// <summary>
/// Los cuatro idiomas del juego (GDD §15) están completos y son coherentes: mismas claves, ninguna vacía, los
/// mismos huecos {0} y todas las claves que usan el contenido y el código existen.
/// </summary>
public partial class TranslationTests
{
    private static readonly string[] Languages = ["es", "en", "pt", "fr"];
    private static readonly string Repo = FindRepo();
    private static readonly Dictionary<string, Dictionary<string, string>> Po =
        Languages.ToDictionary(l => l, l => ReadPo(Path.Combine(Repo, "src", "Game", "i18n", $"{l}.po")));

    private readonly PrototypeContent _content = new();

    [Fact]
    public void Every_language_has_the_same_keys_and_no_empty_text()
    {
        var spanish = Po["es"].Keys.ToHashSet();
        foreach (var language in Languages)
        {
            Assert.Equal(spanish.Order().ToArray(), Po[language].Keys.Order().ToArray());
            Assert.False(Po[language].Any(kv => kv.Value.Trim().Length == 0), language);
        }
    }

    [Fact]
    public void Placeholders_match_in_every_language()
    {
        foreach (var (key, text) in Po["es"])
        {
            var expected = Placeholder().Matches(text).Select(m => m.Value).Order().ToArray();
            foreach (var language in Languages)
                Assert.Equal(expected, Placeholder().Matches(Po[language][key]).Select(m => m.Value).Order().ToArray());
        }
    }

    [Fact]
    public void Every_content_text_is_a_known_key()
    {
        var keys = new List<string>();
        keys.AddRange(_content.AllAttacks.Select(a => a.Name));
        keys.AddRange(_content.AllAttacks.Where(a => a.UnlockedBy is not null).Select(a => a.UnlockedBy!));
        keys.AddRange(_content.AllFamilies.Select(f => f.Name));
        keys.AddRange(_content.AllFamilies.SelectMany(f => f.Forms).Select(f => f.Name));
        keys.AddRange(_content.AllCharacters.SelectMany(c => new[] { c.ResourceName, c.PassiveText }));
        var world = _content.GetWorld(PrototypeContent.Forest);
        keys.Add(world.Name);
        foreach (var rule in world.AdviceRules)
            if (rule.Evaluate([]) is { } advice) keys.Add(advice.Message);
        keys.AddRange(Directory.EnumerateFiles(Path.Combine(Repo, "src", "Game", "content"), "*.room", SearchOption.AllDirectories)
            .Select(f => File.ReadLines(f).First(l => l.StartsWith("name:"))["name:".Length..].Trim()));

        Assert.All(keys, key => Assert.True(Po["es"].ContainsKey(key), $"Falta la clave {key}"));
    }

    [Fact]
    public void Every_dialogue_text_is_a_known_key_and_every_branch_exists()
    {
        var dialogues = Directory.EnumerateFiles(Path.Combine(Repo, "src", "Game", "content", "dialogues"), "*.dlg")
            .Select(f => Domain.Dialogues.DialogueParser.Parse(File.ReadAllText(f))).ToList();
        var ids = dialogues.Select(d => d.Id).ToHashSet();

        Assert.NotEmpty(dialogues);
        foreach (var d in dialogues)
        {
            Assert.All(d.Lines.Select(l => l.Text).Concat(d.Choices.Select(c => c.Text)),
                key => Assert.True(Po["es"].ContainsKey(key), $"Falta la clave {key} ({d.Id})"));
            Assert.All(d.Choices.Where(c => c.Next is not null), c => Assert.True(ids.Contains(c.Next!), $"No hay diálogo {c.Next}"));
        }
    }

    [Fact]
    public void Every_key_used_in_the_code_exists()
    {
        var code = Directory.EnumerateFiles(Path.Combine(Repo, "src"), "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}") && !f.Contains(".godot"))
            .Select(File.ReadAllText);
        var used = code.SelectMany(c => KeyLiteral().Matches(c).Select(m => m.Groups[1].Value))
            .Where(k => !k.EndsWith('_')).ToHashSet(); // "ENEMY_" y similares son prefijos, no claves
        // Claves que se arman con un sufijo: las dos pistas de cada criatura, los tipos de daño y los combos.
        var built = used.Where(k => k.StartsWith("HINT_") && !k.EndsWith("_1") && !k.EndsWith("_2"))
            .SelectMany(k => new[] { $"{k}_1", $"{k}_2" })
            .Concat(Enum.GetValues<DamageType>().Select(t => $"DAMAGE_{(t == DamageType.Lightning ? "LIGHTNING" : t.ToString().ToUpperInvariant())}"))
            .Concat(Enum.GetValues<ComboKind>().Select(c => $"COMBO_{c.ToString().ToUpperInvariant()}"));
        var expected = used.Where(k => !(k.StartsWith("HINT_") && !k.EndsWith("_1") && !k.EndsWith("_2"))).Concat(built);

        Assert.All(expected, key => Assert.True(Po["es"].ContainsKey(key), $"Falta la clave {key}"));
    }

    private static Dictionary<string, string> ReadPo(string path)
    {
        var result = new Dictionary<string, string>();
        string? key = null;
        foreach (var line in File.ReadLines(path))
        {
            if (line.StartsWith("msgid \"")) key = Unquote(line["msgid ".Length..]);
            else if (line.StartsWith("msgstr \"") && key is { Length: > 0 }) result[key] = Unquote(line["msgstr ".Length..]);
        }
        return result;
    }

    private static string Unquote(string quoted) => quoted[1..^1].Replace("\\\"", "\"").Replace("\\\\", "\\");

    private static string FindRepo()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "LaUltimaLlama.sln"))) dir = dir.Parent;
        return dir?.FullName ?? Directory.GetCurrentDirectory();
    }

    [GeneratedRegex(@"\{\d+\}")]
    private static partial Regex Placeholder();

    // "CLAVE_EN_MAYUSCULAS" con un prefijo conocido.
    [GeneratedRegex("\"((?:SPEAKER|DIALOGUE|PROMPT|SELECT|ROLE|STATUS|RESOURCE|PASSIVE|ATTACK|UNLOCK|ENEMY|FAMILY|LEVEL|WORLD|ROOM|SANCTUARY|HINT|CHEST|REFLECTED|IMMATERIAL|GUARD|CRITICAL|BLOCKED|RUNE|BOSS|SHARD|NO|WARD|HUD|DEATH|PAY|FLAME|VICTORY|MESA|ADVICE|ERROR)_?[A-Z0-9_]*)\"")]
    private static partial Regex KeyLiteral();
}
