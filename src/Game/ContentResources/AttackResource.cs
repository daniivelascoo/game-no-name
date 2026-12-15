using Godot;
using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Game.ContentResources;

/// <summary>Ataque editable en el inspector de Godot. Se guarda como .tres en content/.</summary>
[GlobalClass]
public partial class AttackResource : Resource
{
    [Export] public string Id { get; set; } = "";
    [Export] public string DisplayName { get; set; } = "";
    [Export] public DamageType Type { get; set; }
    [Export] public int Power { get; set; }
    [Export] public int GuardDamage { get; set; }
    [Export] public int Cost { get; set; }
    [Export] public float CooldownSeconds { get; set; }
    [Export] public bool AppliesStatus { get; set; }
    [Export] public StatusEffect Status { get; set; }
    [Export] public string UnlockedBy { get; set; } = "";
    [Export] public Texture2D? Icon { get; set; }

    public AttackDefinition ToDomain() => new(
        new AttackId(Id),
        DisplayName,
        Type,
        Power,
        GuardDamage,
        Cost,
        TimeSpan.FromSeconds(CooldownSeconds),
        AppliesStatus ? Status : null,
        string.IsNullOrWhiteSpace(UnlockedBy) ? null : UnlockedBy);
}
