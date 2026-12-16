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
            Attack("tajo_luz", "Tajo de luz", Slash, power: 10, guard: 6, cost: 0, cooldown: 0.4, basic: true),
            Attack("golpe_escudo", "Golpe de escudo", Impact, power: 14, guard: 35, cost: 20, cooldown: 3),
            Attack("embestida_estelar", "Embestida estelar", Impact, power: 12, guard: 25, cost: 25, cooldown: 6, effect: "embestida"),
            Attack("juicio_estelar", "Juicio estelar", Light, power: 10, guard: 15, cost: 35, cooldown: 10, applies: StatusEffect.Exposed),
            Attack("bastion", "Bastión", Impact, power: 0, guard: 0, cost: 15, cooldown: 6, effect: "bastion"),
            // Selene, the Shardweaver (Maná cristalino)
            Attack("esquirla", "Esquirla", Frost, power: 8, guard: 4, cost: 0, cooldown: 0.45, basic: true),
            Attack("prision_cristal", "Prisión de cristal", Frost, power: 10, guard: 10, cost: 30, cooldown: 8, applies: StatusEffect.Frozen, effect: "siembra"),
            Attack("lanza_cristal", "Lanza de cristal", Pierce, power: 18, guard: 10, cost: 15, cooldown: 3, effect: "siembra"),
            Attack("estallido", "Estallido", Impact, power: 14, guard: 30, cost: 25, cooldown: 6, effect: "estallido"),
            Attack("destello_prismatico", "Destello prismático", Light, power: 10, guard: 15, cost: 30, cooldown: 10),
            // Hollow, the Veiled (Corrupción: las habilidades la suben)
            Attack("orbe_vacio", "Orbe del Vacío", Poison, power: 9, guard: 4, cost: 0, cooldown: 0.6, basic: true),
            Attack("grieta", "Grieta", Impact, power: 12, guard: 25, cost: 20, cooldown: 4, effect: "detona"),
            Attack("llama_negra", "Llama negra", Fire, power: 16, guard: 8, cost: 25, cooldown: 6),
            Attack("cadenas_vacio", "Cadenas del Vacío", Lightning, power: 14, guard: 10, cost: 25, cooldown: 7),
            Attack("colapso", "Colapso", Impact, power: 8, guard: 20, cost: 35, cooldown: 12, effect: "colapso"),
            // Wren, the Skyhunter (Impulso)
            Attack("flecha_luz", "Flecha de luz", Pierce, power: 9, guard: 4, cost: 0, cooldown: 0.35, basic: true),
            Attack("flecha_helada", "Flecha helada", Frost, power: 10, guard: 8, cost: 15, cooldown: 3),
            Attack("lluvia_flechas", "Lluvia de flechas", Pierce, power: 8, guard: 10, cost: 30, cooldown: 7),
            Attack("flecha_ignea", "Flecha ígnea", Fire, power: 16, guard: 8, cost: 20, cooldown: 5),
            Attack("cometa", "Cometa", Light, power: 10, guard: 15, cost: 25, cooldown: 6, effect: "cometa"),
            // Ash, the Lanternkeeper (Ascuas)
            Attack("brasa", "Brasa", Fire, power: 8, guard: 4, cost: 0, cooldown: 0.45, basic: true),
            Attack("farol_ardiente", "Farol ardiente", Fire, power: 14, guard: 10, cost: 25, cooldown: 5),
            Attack("humo_venenoso", "Humo venenoso", Poison, power: 6, guard: 0, cost: 20, cooldown: 6, applies: StatusEffect.Poisoned),
            Attack("abrigo_brasas", "Abrigo de brasas", Fire, power: 0, guard: 0, cost: 30, cooldown: 14, effect: "salvaguarda"),
            Attack("luz_farol", "Luz del farol", Light, power: 8, guard: 15, cost: 30, cooldown: 10, applies: StatusEffect.Exposed, effect: "replanta_farol"),
            // Botín (tarea 04): habilidades que se consiguen durante la partida.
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
            new CharacterClass(Aegis, "Aegis", "the Starbound", CharacterRole.Tank, "Égida", "escudo_estelar",
                [new("golpe_escudo"), new("embestida_estelar"), new("juicio_estelar"), new("bastion")])
            {
                ResourceId = "egida", BasicAttack = new("tajo_luz"), Difficulty = 1,
                PassiveText = "Escudo estelar: con Bastión absorbe proyectiles; cada uno potencia su siguiente golpe.",
            },
            new CharacterClass(Selene, "Selene", "the Shardweaver", CharacterRole.Control, "Maná cristalino", "siembra_cristales",
                [new("prision_cristal"), new("lanza_cristal"), new("estallido"), new("destello_prismatico")])
            {
                ResourceId = "mana_cristalino", BasicAttack = new("esquirla"), Difficulty = 2,
                PassiveText = "Siembra de cristales: sus habilidades dejan cristales que congelan o estallan.",
            },
            new CharacterClass(Hollow, "Hollow", "the Veiled", CharacterRole.AreaMage, "Corrupción", "marca_vacio",
                [new("grieta"), new("llama_negra"), new("cadenas_vacio"), new("colapso")])
            {
                ResourceId = "corrupcion", BasicAttack = new("orbe_vacio"), Difficulty = 3,
                PassiveText = "Marca del Vacío: sus golpes marcan y sus habilidades detonan las marcas. Al máximo de Corrupción pega más y se daña.",
            },
            new CharacterClass(Wren, "Wren", "the Skyhunter", CharacterRole.Archer, "Impulso", "estela_cometa",
                [new("flecha_helada"), new("lluvia_flechas"), new("flecha_ignea"), new("cometa")])
            {
                ResourceId = "impulso", BasicAttack = new("flecha_luz"), DashCharges = 2, Difficulty = 2,
                PassiveText = "Estela de cometa: doble esquiva; cada crítico recarga el Impulso.",
            },
            new CharacterClass(Ash, "Ash", "the Lanternkeeper", CharacterRole.Support, "Ascuas", "farol_campana",
                [new("farol_ardiente"), new("humo_venenoso"), new("abrigo_brasas"), new("luz_farol")])
            {
                ResourceId = "ascuas", BasicAttack = new("brasa"), Difficulty = 2,
                PassiveText = "Farol de campaña: planta su farol en cada sala; lanza brasas y cura al recoger ascuas.",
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
        StatusEffect? applies = null, string? unlockedBy = null, bool basic = false, string? effect = null) =>
        new(new AttackId(id), name, type, power, guard, cost, TimeSpan.FromSeconds(cooldown), applies, unlockedBy, basic, effect);

    private static EnemyForm Form(string name, int min, int max, int health, int guard, Resistances resistances, string behaviour) =>
        new(name, new LevelRange(min, max), health, health / 10, guard, guard / 20, resistances, behaviour, StatusSet.Empty);
}
