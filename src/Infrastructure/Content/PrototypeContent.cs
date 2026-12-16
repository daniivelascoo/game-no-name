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
    public static readonly CharacterClassId Aegis = new("aegis");
    public static readonly CharacterClassId Selene = new("selene");
    public static readonly CharacterClassId Hollow = new("hollow");
    public static readonly CharacterClassId Wren = new("wren");
    public static readonly CharacterClassId Ash = new("ash");

    private readonly Dictionary<AttackId, AttackDefinition> _attacks;
    private readonly Dictionary<EnemyFamilyId, EnemyFamily> _families;
    private readonly Dictionary<CharacterClassId, CharacterClass> _characters;
    private readonly Dictionary<WorldId, WorldDefinition> _worlds;

    public PrototypeContent()
    {
        _attacks = new[]
        {
            // Aegis, the Starbound (Égida)
            Attack("tajo_luz", Slash, power: 10, guard: 6, cost: 0, cooldown: 0.4, basic: true),
            Attack("golpe_escudo", Impact, power: 14, guard: 35, cost: 20, cooldown: 3),
            Attack("embestida_estelar", Impact, power: 12, guard: 25, cost: 25, cooldown: 6, effect: "embestida"),
            Attack("juicio_estelar", Light, power: 10, guard: 15, cost: 35, cooldown: 10, applies: StatusEffect.Exposed),
            Attack("bastion", Impact, power: 0, guard: 0, cost: 15, cooldown: 6, effect: "bastion"),
            // Selene, the Shardweaver (Maná cristalino)
            Attack("esquirla", Frost, power: 8, guard: 4, cost: 0, cooldown: 0.45, basic: true),
            Attack("prision_cristal", Frost, power: 10, guard: 10, cost: 30, cooldown: 8, applies: StatusEffect.Frozen, effect: "siembra"),
            Attack("lanza_cristal", Pierce, power: 18, guard: 10, cost: 15, cooldown: 3, effect: "siembra"),
            Attack("estallido", Impact, power: 14, guard: 30, cost: 25, cooldown: 6, effect: "estallido"),
            Attack("destello_prismatico", Light, power: 10, guard: 15, cost: 30, cooldown: 10),
            // Hollow, the Veiled (Corrupción: las habilidades la suben)
            Attack("orbe_vacio", Poison, power: 9, guard: 4, cost: 0, cooldown: 0.6, basic: true),
            Attack("grieta", Impact, power: 12, guard: 25, cost: 20, cooldown: 4, effect: "detona"),
            Attack("llama_negra", Fire, power: 16, guard: 8, cost: 25, cooldown: 6),
            Attack("cadenas_vacio", Lightning, power: 14, guard: 10, cost: 25, cooldown: 7),
            Attack("colapso", Impact, power: 8, guard: 20, cost: 35, cooldown: 12, effect: "colapso"),
            // Wren, the Skyhunter (Impulso)
            Attack("flecha_luz", Pierce, power: 9, guard: 4, cost: 0, cooldown: 0.35, basic: true),
            Attack("flecha_helada", Frost, power: 10, guard: 8, cost: 15, cooldown: 3),
            Attack("lluvia_flechas", Pierce, power: 8, guard: 10, cost: 30, cooldown: 7),
            Attack("flecha_ignea", Fire, power: 16, guard: 8, cost: 20, cooldown: 5),
            Attack("cometa", Light, power: 10, guard: 15, cost: 25, cooldown: 6, effect: "cometa"),
            // Ash, the Lanternkeeper (Ascuas)
            Attack("brasa", Fire, power: 8, guard: 4, cost: 0, cooldown: 0.45, basic: true),
            Attack("farol_ardiente", Fire, power: 14, guard: 10, cost: 25, cooldown: 5),
            Attack("humo_venenoso", Poison, power: 6, guard: 0, cost: 20, cooldown: 6, applies: StatusEffect.Poisoned),
            Attack("abrigo_brasas", Fire, power: 0, guard: 0, cost: 30, cooldown: 14, effect: "salvaguarda"),
            Attack("luz_farol", Light, power: 8, guard: 15, cost: 30, cooldown: 10, applies: StatusEffect.Exposed, effect: "replanta_farol"),
            // Botín (tarea 04): habilidades que se consiguen durante la partida.
            Attack("tajo", Slash, power: 10, guard: 5, cost: 0, cooldown: 0.4),
            Attack("volteo", Impact, power: 14, guard: 30, cost: 10, cooldown: 3),
            Attack("lanza_luz", Pierce, power: 16, guard: 10, cost: 15, cooldown: 4),
            Attack("llamarada", Fire, power: 18, guard: 8, cost: 20, cooldown: 6),
            Attack("ventisca", Frost, power: 12, guard: 8, cost: 20, cooldown: 6),
            Attack("chispa", Lightning, power: 16, guard: 10, cost: 25, cooldown: 8),
            Attack("destello", Light, power: 8, guard: 15, cost: 30, cooldown: 12),
            Attack("esporas", Poison, power: 6, guard: 0, cost: 15, cooldown: 5, applies: StatusEffect.Poisoned),
            Attack("raices", Impact, power: 12, guard: 40, cost: 25, cooldown: 10, unlockedBy: "UNLOCK_REY_CIERVO"),
            Attack("marea", Impact, power: 10, guard: 20, cost: 30, cooldown: 10, applies: StatusEffect.Wet, unlockedBy: "UNLOCK_SACERDOTISA"),
        }.ToDictionary(a => a.Id);

        _families = new[]
        {
            // Bestiario del Bosque Umbrío (D-037). Cada familia tiene tres formas: 1-19, 20-39 y 40-60.
            new EnemyFamily(Wisps, "FAMILY_FATUOS",
            [
                Form("ENEMY_FATUO_1", 1, 19, health: 20, guard: 10, Resistances.Of((Fire, 0)), "explota_al_morir"),
                Form("ENEMY_FATUO_2", 20, 39, health: 60, guard: 20, Resistances.Of((Fire, 0)), "explota_al_morir"),
                Form("ENEMY_FATUO_3", 40, 60, health: 180, guard: 60, Resistances.Of((Fire, 0), (Light, 0.5)), "explota_al_morir"),
            ]),
            new EnemyFamily(Beetles, "FAMILY_ESCARABAJOS",
            [
                Form("ENEMY_ESCARABAJO_1", 1, 19, health: 30, guard: 30, Resistances.Of((Slash, 0)), "voltear_para_exponer"),
                Form("ENEMY_ESCARABAJO_2", 20, 39, health: 90, guard: 60, Resistances.Of((Slash, 0), (Pierce, 0.5)), "voltear_para_exponer"),
                Form("ENEMY_ESCARABAJO_3", 40, 60, health: 260, guard: 140, Resistances.Of((Slash, 0), (Pierce, 0.5)), "voltear_para_exponer"),
            ]),
            new EnemyFamily(Barks, "FAMILY_CORTEZAS",
            [
                Form("ENEMY_CORTEZA_1", 1, 19, health: 40, guard: 30, Resistances.Of((Slash, 0.5)), "bloquea_de_frente"),
                Form("ENEMY_CORTEZA_2", 20, 39, health: 110, guard: 60, Resistances.Of((Slash, 0.5)), "bloquea_de_frente"),
                Form("ENEMY_CORTEZA_3", 40, 60, health: 300, guard: 140, Resistances.Of((Slash, 0.5), (Poison, 0.5)), "bloquea_de_frente"),
            ]),
            new EnemyFamily(Boars, "FAMILY_JABALIES",
            [
                Form("ENEMY_JABALI_1", 1, 19, health: 40, guard: 30, Resistances.Of((Pierce, 0.5)), "embiste"),
                Form("ENEMY_JABALI_2", 20, 39, health: 100, guard: 60, Resistances.Of((Pierce, 0.5), (Slash, 0.75)), "embiste"),
                Form("ENEMY_JABALI_3", 40, 60, health: 280, guard: 140, Resistances.Of((Pierce, 0.5), (Slash, 0.75)), "embiste"),
            ]),
            new EnemyFamily(Owls, "FAMILY_BUHOS",
            [
                Form("ENEMY_BUHO_1", 1, 19, health: 30, guard: 20, Resistances.None, "runa_refleja"),
                Form("ENEMY_BUHO_2", 20, 39, health: 90, guard: 50, Resistances.None, "runa_refleja"),
                Form("ENEMY_BUHO_3", 40, 60, health: 240, guard: 120, Resistances.Of((Pierce, 0.75)), "runa_refleja"),
            ]),
            new EnemyFamily(Bears, "FAMILY_OSOS",
            [
                Form("ENEMY_OSO_1", 1, 19, health: 70, guard: 40, Resistances.Of((Poison, 0)), "regenera_en_moho"),
                Form("ENEMY_OSO_2", 20, 39, health: 180, guard: 90, Resistances.Of((Poison, 0), (Slash, 0.75)), "regenera_en_moho"),
                Form("ENEMY_OSO_3", 40, 60, health: 420, guard: 180, Resistances.Of((Poison, 0), (Slash, 0.5)), "regenera_en_moho"),
            ]),
            new EnemyFamily(StagKing, "FAMILY_REY_CIERVO",
            [
                new EnemyForm("ENEMY_REY_CIERVO", new LevelRange(1, 60), 900, 25, 200, 4,
                    Resistances.Of((Poison, 0), (Slash, 0.75)), "rey_ciervo", StatusSet.Empty),
            ]),
        }.ToDictionary(f => f.Id);

        _characters = new[]
        {
            new CharacterClass(Aegis, "Aegis", "the Starbound", CharacterRole.Tank, "RESOURCE_EGIDA", "escudo_estelar",
                [new("golpe_escudo"), new("embestida_estelar"), new("juicio_estelar"), new("bastion")])
            {
                ResourceId = "egida", BasicAttack = new("tajo_luz"), Difficulty = 1,
                PassiveText = "PASSIVE_ESCUDO_ESTELAR",
            },
            new CharacterClass(Selene, "Selene", "the Shardweaver", CharacterRole.Control, "RESOURCE_MANA_CRISTALINO", "siembra_cristales",
                [new("prision_cristal"), new("lanza_cristal"), new("estallido"), new("destello_prismatico")])
            {
                ResourceId = "mana_cristalino", BasicAttack = new("esquirla"), Difficulty = 2,
                PassiveText = "PASSIVE_SIEMBRA_CRISTALES",
            },
            new CharacterClass(Hollow, "Hollow", "the Veiled", CharacterRole.AreaMage, "RESOURCE_CORRUPCION", "marca_vacio",
                [new("grieta"), new("llama_negra"), new("cadenas_vacio"), new("colapso")])
            {
                ResourceId = "corrupcion", BasicAttack = new("orbe_vacio"), Difficulty = 3,
                PassiveText = "PASSIVE_MARCA_VACIO",
            },
            new CharacterClass(Wren, "Wren", "the Skyhunter", CharacterRole.Archer, "RESOURCE_IMPULSO", "estela_cometa",
                [new("flecha_helada"), new("lluvia_flechas"), new("flecha_ignea"), new("cometa")])
            {
                ResourceId = "impulso", BasicAttack = new("flecha_luz"), DashCharges = 2, Difficulty = 2,
                PassiveText = "PASSIVE_ESTELA_COMETA",
            },
            new CharacterClass(Ash, "Ash", "the Lanternkeeper", CharacterRole.Support, "RESOURCE_ASCUAS", "farol_campana",
                [new("farol_ardiente"), new("humo_venenoso"), new("abrigo_brasas"), new("luz_farol")])
            {
                ResourceId = "ascuas", BasicAttack = new("brasa"), Difficulty = 2,
                PassiveText = "PASSIVE_FAROL_CAMPANA",
            },
        }.ToDictionary(c => c.Id);

        _worlds = new Dictionary<WorldId, WorldDefinition>
        {
            [Forest] = new(Forest, "WORLD_BOSQUE", WorldAffinity.Of((Fire, 1.5), (Poison, 0.5)), [Wisps, Beetles, Barks, Boars, Owls, Bears],
            [
                new RequiresDamageTypeRule(Impact, "ADVICE_NO_IMPACT"),
                new RequiresDamageTypeRule(Fire, "ADVICE_NO_FIRE"),
                new RequiresDamageTypeRule(Light, "ADVICE_NO_LIGHT"),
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
        string id, DamageType type, int power, int guard, int cost, double cooldown,
        StatusEffect? applies = null, string? unlockedBy = null, bool basic = false, string? effect = null) =>
        new(new AttackId(id), $"ATTACK_{id.ToUpperInvariant()}", type, power, guard, cost, TimeSpan.FromSeconds(cooldown), applies, unlockedBy, basic, effect);

    private static EnemyForm Form(string name, int min, int max, int health, int guard, Resistances resistances, string behaviour) =>
        new(name, new LevelRange(min, max), health, health / 10, guard, guard / 20, resistances, behaviour, StatusSet.Empty);
}
