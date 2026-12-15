using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Domain.Characters;
using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Enemies;
using LaUltimaLlama.Domain.Loadouts;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Domain.Worlds;
using static LaUltimaLlama.Domain.Shared.DamageType;

namespace LaUltimaLlama.Infrastructure.Content;

/// <summary>
/// Contenido del primer prototipo (Bosque Umbrío) escrito en código.
/// En el juego, el mismo contenido sale de los recursos .tres; esta clase sirve para pruebas y para arrancar.
/// </summary>
public sealed class PrototypeContent : IContentCatalog
{
    public static readonly WorldId Forest = new("bosque");
    public static readonly EnemyFamilyId Mushrooms = new("setas");
    public static readonly EnemyFamilyId Beetles = new("escarabajos");
    public static readonly EnemyFamilyId Guardian = new("guardian_musgoso");
    public static readonly CharacterClassId Tilo = new("tilo");
    public static readonly CharacterClassId Brena = new("brena");
    public static readonly CharacterClassId Ix = new("ix");
    public static readonly CharacterClassId Nox = new("nox");
    public static readonly CharacterClassId Maela = new("maela");

    private readonly Dictionary<AttackId, AttackDefinition> _attacks;
    private readonly Dictionary<EnemyFamilyId, EnemyFamily> _families;
    private readonly Dictionary<CharacterClassId, CharacterClass> _characters;
    private readonly Dictionary<WorldId, WorldDefinition> _worlds;

    public PrototypeContent()
    {
        _attacks = new[]
        {
            Attack("baston", "Golpe de bastón", Slash, power: 8, guard: 4, cost: 0, cooldown: 0.35, basic: true),
            Attack("tajo", "Tajo de farol", Slash, power: 10, guard: 5, cost: 0, cooldown: 0.4),
            Attack("volteo", "Golpe de volteo", Impact, power: 14, guard: 30, cost: 10, cooldown: 3),
            Attack("lanza_luz", "Lanza de luz", Pierce, power: 16, guard: 10, cost: 15, cooldown: 4),
            Attack("llamarada", "Llamarada", Fire, power: 18, guard: 8, cost: 20, cooldown: 6),
            Attack("ventisca", "Ventisca corta", Frost, power: 12, guard: 8, cost: 20, cooldown: 6),
            Attack("chispa", "Chispa encadenada", Lightning, power: 16, guard: 10, cost: 25, cooldown: 8),
            Attack("destello", "Destello", Light, power: 8, guard: 15, cost: 30, cooldown: 12),
            Attack("esporas", "Frasco de esporas", Poison, power: 6, guard: 0, cost: 15, cooldown: 5, applies: StatusEffect.Poisoned),
            Attack("raices", "Raíces atrapadoras", Impact, power: 12, guard: 40, cost: 25, cooldown: 10, unlockedBy: "Derrota al Guardián Musgoso"),
            Attack("marea", "Marea", Impact, power: 10, guard: 20, cost: 30, cooldown: 10, applies: StatusEffect.Wet, unlockedBy: "Derrota a la Sacerdotisa Ahogada"),
        }.ToDictionary(a => a.Id);

        _families = new[]
        {
            new EnemyFamily(Mushrooms, "Setas",
            [
                Form("Brotín", 1, 19, health: 20, guard: 10, Resistances.None, "explota_al_morir"),
                Form("Seta Agria", 20, 39, health: 60, guard: 40, Resistances.Of((Slash, 0.5)), "bloquea_de_frente"),
                Form("Rey Moho", 40, 60, health: 220, guard: 120, Resistances.Of((Poison, 0), (Slash, 0.5)), "regenera_en_moho"),
            ]),
            new EnemyFamily(Beetles, "Escarabajos",
            [
                Form("Escarabajo Verde", 1, 19, health: 30, guard: 30, Resistances.Of((Slash, 0)), "voltear_para_exponer"),
                Form("Escarabajo Cornudo", 20, 39, health: 90, guard: 60, Resistances.Of((Slash, 0), (Pierce, 0.5)), "embiste"),
                Form("Escarabajo Rúnico", 40, 60, health: 260, guard: 140, Resistances.Of((Slash, 0)), "runa_refleja"),
            ]),
            new EnemyFamily(Guardian, "El Guardián Musgoso",
            [
                new EnemyForm("El Guardián Musgoso", new LevelRange(1, 60), 900, 25, 200, 4,
                    Resistances.Of((Poison, 0), (Slash, 0.75)), "guardian_musgoso", StatusSet.Empty),
            ]),
        }.ToDictionary(f => f.Id);

        _characters = new[]
        {
            new CharacterClass(Tilo, "Tilo", "El Farolero", CharacterRole.Balanced, "Luz del farol", "revelar",
                [new("volteo"), new("lanza_luz"), new("llamarada"), new("destello")])
            {
                BasicAttack = new("baston"),
                PassiveText = "Revelar: el farol muestra el punto débil de los enemigos cercanos.",
                Goal = "Encontrar a su abuelo, que bajó al Abismo y no volvió.",
                Difficulty = 1,
            },
            new CharacterClass(Brena, "Brena", "La Guardiana", CharacterRole.Defender, "Guardia", "parada_perfecta", [])
            {
                PassiveText = "Parada perfecta: bloquear a tiempo aturde y devuelve el golpe.",
                Goal = "Rescatar lo que quede de la ciudad que el Abismo se tragó.",
                Difficulty = 2, IsAvailable = false,
            },
            new CharacterClass(Ix, "Ix", "El Arcanista de Ceniza", CharacterRole.Elementalist, "Maná", "resonancia", [])
            {
                PassiveText = "Resonancia: dos elementos distintos seguidos hacen un 30 % más.",
                Goal = "Demostrar que el poder del Abismo se puede dominar.",
                Difficulty = 3, IsAvailable = false,
            },
            new CharacterClass(Nox, "Nox", "La Acechadora", CharacterRole.Assassin, "Sombra", "penumbra", [])
            {
                PassiveText = "Penumbra: invisible en la oscuridad; su primer golpe es crítico.",
                Goal = "Recuperar el fragmento de la Llama que robó y perdió.",
                Difficulty = 3, IsAvailable = false,
            },
            new CharacterClass(Maela, "Maela", "La Alquimista", CharacterRole.Support, "Reactivos", "destilacion", [])
            {
                PassiveText = "Destilación: cada poción tiene doble efecto y se puede lanzar.",
                Goal = "Encontrar la cura de la corrupción que crea a los monstruos.",
                Difficulty = 2, IsAvailable = false,
            },
        }.ToDictionary(c => c.Id);

        _worlds = new Dictionary<WorldId, WorldDefinition>
        {
            [Forest] = new(Forest, "Bosque Umbrío", WorldAffinity.Of((Fire, 1.5), (Poison, 0.5)), [Mushrooms, Beetles],
            [
                new RequiresDamageTypeRule(Impact, "Sin Impacto: los Escarabajos y la Seta Agria serán muy difíciles."),
                new RequiresDamageTypeRule(Fire, "Sin Fuego: el Rey Moho se regenerará sobre el moho."),
                new RequiresDamageTypeRule(Pierce, "Sin Perforación: no podrás apagar las runas del Guardián desde lejos."),
            ]),
        };
    }

    public IReadOnlyList<CharacterClass> AllCharacters => [.. _characters.Values];

    public AttackDefinition GetAttack(AttackId id) => Find(_attacks, id, "ataque");
    public EnemyFamily GetFamily(EnemyFamilyId id) => Find(_families, id, "familia");
    public CharacterClass GetCharacter(CharacterClassId id) => Find(_characters, id, "Portador");
    public WorldDefinition GetWorld(WorldId id) => Find(_worlds, id, "mundo");

    public IEnumerable<AttackDefinition> AllAttacks => _attacks.Values;

    public IEnumerable<EnemyFamily> AllFamilies => _families.Values;

    private static TValue Find<TKey, TValue>(Dictionary<TKey, TValue> source, TKey key, string what) where TKey : notnull =>
        source.TryGetValue(key, out var value) ? value : throw new KeyNotFoundException($"No existe el {what} «{key}».");

    private static AttackDefinition Attack(
        string id, string name, DamageType type, int power, int guard, int cost, double cooldown,
        StatusEffect? applies = null, string? unlockedBy = null, bool basic = false) =>
        new(new AttackId(id), name, type, power, guard, cost, TimeSpan.FromSeconds(cooldown), applies, unlockedBy, basic);

    private static EnemyForm Form(string name, int min, int max, int health, int guard, Resistances resistances, string behaviour) =>
        new(name, new LevelRange(min, max), health, health / 10, guard, guard / 20, resistances, behaviour, StatusSet.Empty);
}
