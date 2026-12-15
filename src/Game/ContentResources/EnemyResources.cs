using Godot;
using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Enemies;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Game.ContentResources;

/// <summary>Resistencia a un tipo de daño: 0 = inmune, 0,5 = la mitad, 1,5 = débil.</summary>
[GlobalClass]
public partial class ResistanceResource : Resource
{
    [Export] public DamageType Type { get; set; }
    [Export] public float Multiplier { get; set; } = 1f;
}

/// <summary>Una forma de una familia (Brotín, Seta Agria…).</summary>
[GlobalClass]
public partial class EnemyFormResource : Resource
{
    [Export] public string DisplayName { get; set; } = "";
    [Export] public int MinLevel { get; set; } = 1;
    [Export] public int MaxLevel { get; set; } = 19;
    [Export] public int BaseHealth { get; set; }
    [Export] public int HealthPerLevel { get; set; }
    [Export] public int BaseGuard { get; set; }
    [Export] public int GuardPerLevel { get; set; }
    [Export] public string BehaviourId { get; set; } = "";
    [Export] public Godot.Collections.Array<ResistanceResource> Resistances { get; set; } = [];
    [Export] public SpriteFrames? Sprite { get; set; }

    public EnemyForm ToDomain() => new(
        DisplayName,
        new LevelRange(MinLevel, MaxLevel),
        BaseHealth,
        HealthPerLevel,
        BaseGuard,
        GuardPerLevel,
        Domain.Combat.Resistances.Of(Resistances.Select(r => (r.Type, (double)r.Multiplier)).ToArray()),
        BehaviourId,
        StatusSet.Empty);
}

/// <summary>Familia de enemigos. Al convertirla, el dominio comprueba que las formas no dejen huecos.</summary>
[GlobalClass]
public partial class EnemyFamilyResource : Resource
{
    [Export] public string Id { get; set; } = "";
    [Export] public string DisplayName { get; set; } = "";
    [Export] public Godot.Collections.Array<EnemyFormResource> Forms { get; set; } = [];

    public EnemyFamily ToDomain() => new(new EnemyFamilyId(Id), DisplayName, Forms.Select(f => f.ToDomain()));
}
