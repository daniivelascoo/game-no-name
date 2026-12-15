using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Enemies;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Ai;

/// <summary>Lo que el enemigo percibe en este fotograma. Lo rellena la presentación.</summary>
public sealed record Perception(
    Vec2 Self,
    Vec2 Player,
    float Dt,
    bool OnMoss = false,
    bool HitWall = false,
    int MinionsAlive = 0,
    int RunesLit = 0);

/// <summary>Algo que el enemigo hace además de moverse. La presentación lo convierte en nodos y efectos.</summary>
public abstract record EnemyAction;

public sealed record FireProjectile(Vec2 Direction, float Speed, int HalfHearts, DamageType Type, string Visual) : EnemyAction;

public sealed record SpawnMinions(EnemyFamilyId Family, int Level, int Count) : EnemyAction;

/// <summary>Nube de esporas: daña a quien esté dentro. El Fuego la quema.</summary>
public sealed record SporeCloud(Vec2 At, float Radius, float Duration, int HalfHeartsPerSecond) : EnemyAction;

/// <summary>Raíces que brotan del suelo tras un aviso.</summary>
public sealed record RootSpikes(Vec2 At, float Delay, float Radius, int HalfHearts) : EnemyAction;

public sealed record BossPhaseChanged(int Phase) : EnemyAction;

/// <summary>Decisión del fotograma: velocidad deseada, postura para la animación, acciones y daño por contacto.</summary>
public sealed record EnemyIntent(Vec2 Velocity, string Pose, IReadOnlyList<EnemyAction> Actions, int ContactHalfHearts)
{
    public static EnemyIntent Idle(string pose = "quieto") => new(Vec2.Zero, pose, [], 0);
}

/// <summary>Cómo llega un golpe tras pasar por las defensas propias del enemigo.</summary>
public sealed record IncomingHit(Hit Hit, bool Reflected = false);

/// <summary>
/// Comportamiento de un enemigo. Cada forma tiene el suyo (Strategy) y se registra por nombre en
/// <see cref="BrainRegistry"/>, así que un comportamiento nuevo no obliga a tocar los demás.
/// </summary>
public interface IEnemyBrain
{
    Vec2 Facing { get; }
    EnemyIntent Think(Enemy enemy, Perception perception);
    IncomingHit ModifyIncoming(Enemy enemy, Hit hit, Vec2 attackerPosition, Vec2 selfPosition);
    void AfterHit(Enemy enemy, Hit hit, HitOutcome outcome);
    IReadOnlyList<EnemyAction> OnDeath(Enemy enemy, Vec2 position);
}
