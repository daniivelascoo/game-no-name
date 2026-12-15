using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Combat;

/// <summary>Lo que produce un ataque antes de tocar al objetivo.</summary>
public sealed record Hit(DamageType Type, int Damage, int GuardDamage, StatusEffect? AppliesStatus = null);
