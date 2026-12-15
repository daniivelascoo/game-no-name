namespace LaUltimaLlama.Domain.Shared;

/// <summary>Algo que ha ocurrido en el dominio. La presentación se suscribe para animar y sonar.</summary>
public interface IDomainEvent;

public sealed record GuardBroken(string TargetName) : IDomainEvent;

public sealed record ComboTriggered(string TargetName, ComboKind Combo) : IDomainEvent;

public sealed record EnemyDefeated(EnemyFamilyId Family, string FormName, int Level) : IDomainEvent;

public sealed record PlayerDied(WorldId World, string KilledBy, int KillerLevel) : IDomainEvent;
