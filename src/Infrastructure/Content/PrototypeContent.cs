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
    public static readonly EnemyFamilyId Wisps = new("fatuos");
    public static readonly EnemyFamilyId Beetles = new("escarabajos");
    public static readonly EnemyFamilyId Barks = new("cortezas");
    public static readonly EnemyFamilyId Boars = new("jabalies");
    public static readonly EnemyFamilyId Owls = new("buhos");
    public static readonly EnemyFamilyId Bears = new("osos");
    public static readonly EnemyFamilyId StagKing = new("rey_ciervo");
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
            Attack("raices", "Raíces atrapadoras", Impact, power: 12, guard: 40, cost: 25, cooldown: 10, unlockedBy: "Derrota al Rey Ciervo"),
            Attack("marea", "Marea", Impact, power: 10, guard: 20, cost: 30, cooldown: 10, applies: StatusEffect.Wet, unlockedBy: "Derrota a la Sacerdotisa Ahogada"),
        }.ToDictionary(a => a.Id);

        _families = new[]
        {
            // Bestiario del Bosque Umbrío (D-037). Cada familia tiene tres formas: 1-19, 20-39 y 40-60.
            new EnemyFamily(Wisps, "Fatuos",
            [
                Form("Fatuo", 1, 19, health: 20, guard: 10, Resistances.Of((Fire, 0)), "explota_al_morir"),
                Form("Fatuo voraz", 20, 39, health: 60, guard: 20, Resistances.Of((Fire, 0)), "explota_al_morir"),
                Form("Fatuo del abismo", 40, 60, health: 180, guard: 60, Resistances.Of((Fire, 0), (Light, 0.5)), "explota_al_morir"),
            ]),
            new EnemyFamily(Beetles, "Escarabajos",
            [
                Form("Escarabajo de obsidiana", 1, 19, health: 30, guard: 30, Resistances.Of((Slash, 0)), "voltear_para_exponer"),
                Form("Escarabajo de cristal", 20, 39, health: 90, guard: 60, Resistances.Of((Slash, 0), (Pierce, 0.5)), "voltear_para_exponer"),
                Form("Escarabajo coronado", 40, 60, health: 260, guard: 140, Resistances.Of((Slash, 0), (Pierce, 0.5)), "voltear_para_exponer"),
            ]),
            new EnemyFamily(Barks, "Cortezas",
            [
                Form("Corteza hueca", 1, 19, health: 40, guard: 30, Resistances.Of((Slash, 0.5)), "bloquea_de_frente"),
                Form("Corteza nudosa", 20, 39, health: 110, guard: 60, Resistances.Of((Slash, 0.5)), "bloquea_de_frente"),
                Form("Corteza ancestral", 40, 60, health: 300, guard: 140, Resistances.Of((Slash, 0.5), (Poison, 0.5)), "bloquea_de_frente"),
            ]),
            new EnemyFamily(Boars, "Jabalíes",
            [
                Form("Jabalí espinoso", 1, 19, health: 40, guard: 30, Resistances.Of((Pierce, 0.5)), "embiste"),
                Form("Jabalí de cuarzo", 20, 39, health: 100, guard: 60, Resistances.Of((Pierce, 0.5), (Slash, 0.75)), "embiste"),
                Form("Jabalí colmillo de vacío", 40, 60, health: 280, guard: 140, Resistances.Of((Pierce, 0.5), (Slash, 0.75)), "embiste"),
            ]),
            new EnemyFamily(Owls, "Búhos",
            [
                Form("Búho rúnico", 1, 19, health: 30, guard: 20, Resistances.None, "runa_refleja"),
                Form("Búho vigía", 20, 39, health: 90, guard: 50, Resistances.None, "runa_refleja"),
                Form("Gran búho rúnico", 40, 60, health: 240, guard: 120, Resistances.Of((Pierce, 0.75)), "runa_refleja"),
            ]),
            new EnemyFamily(Bears, "Osos",
            [
                Form("Oso de musgo", 1, 19, health: 70, guard: 40, Resistances.Of((Poison, 0)), "regenera_en_moho"),
                Form("Oso cristalino", 20, 39, health: 180, guard: 90, Resistances.Of((Poison, 0), (Slash, 0.75)), "regenera_en_moho"),
                Form("Oso del abismo", 40, 60, health: 420, guard: 180, Resistances.Of((Poison, 0), (Slash, 0.5)), "regenera_en_moho"),
            ]),
            new EnemyFamily(StagKing, "El Rey Ciervo",
            [
                new EnemyForm("El Rey Ciervo", new LevelRange(1, 60), 900, 25, 200, 4,
                    Resistances.Of((Poison, 0), (Slash, 0.75)), "rey_ciervo", StatusSet.Empty),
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
            [Forest] = new(Forest, "Bosque Umbrío", WorldAffinity.Of((Fire, 1.5), (Poison, 0.5)), [Wisps, Beetles, Barks, Boars, Owls, Bears],
            [
                new RequiresDamageTypeRule(Impact, "Sin Impacto: no podrás voltear Escarabajos ni frenar Jabalíes."),
                new RequiresDamageTypeRule(Fire, "Sin Fuego: los Osos se curarán en el musgo y las Cortezas te bloquearán."),
                new RequiresDamageTypeRule(Light, "Sin Luz: los Búhos rúnicos reflejarán tu magia."),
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
