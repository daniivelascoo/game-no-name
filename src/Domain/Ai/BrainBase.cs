using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Enemies;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Ai;

/// <summary>Utilidades comunes: deambular, perseguir y comprobar si un golpe llega de frente.</summary>
public abstract class BrainBase(int seed) : IEnemyBrain
{
    protected readonly Random Random = new(seed);
    private Vec2 _wanderDirection = Vec2.Zero;
    private float _wanderTimer;

    public Vec2 Facing { get; protected set; } = new(0, 1);

    public abstract EnemyIntent Think(Enemy enemy, Perception perception);

    public virtual IncomingHit ModifyIncoming(Enemy enemy, Hit hit, Vec2 attackerPosition, Vec2 selfPosition) => new(hit);

    public virtual void AfterHit(Enemy enemy, Hit hit, HitOutcome outcome) { }

    public virtual IReadOnlyList<EnemyAction> OnDeath(Enemy enemy, Vec2 position) => [];

    protected Vec2 Wander(float dt, float speed)
    {
        _wanderTimer -= dt;
        if (_wanderTimer <= 0)
        {
            _wanderTimer = 1.2f + (float)Random.NextDouble();
            _wanderDirection = Random.Next(4) == 0 ? Vec2.Zero : Vec2.FromAngle((float)(Random.NextDouble() * Math.PI * 2));
        }
        return _wanderDirection * speed;
    }

    protected Vec2 Toward(Perception p, float speed)
    {
        var dir = (p.Player - p.Self).Normalized;
        Facing = dir.Length > 0 ? dir : Facing;
        return dir * speed;
    }

    /// <summary>True si el atacante está delante del enemigo (dentro de unos ±70°).</summary>
    protected bool IsFromFront(Vec2 attacker, Vec2 self) => Facing.Dot((attacker - self).Normalized) > 0.35f;

    protected static void FlipOver(Enemy enemy, float seconds)
    {
        enemy.AddStatus(StatusEffect.Stunned, seconds);
        enemy.AddStatus(StatusEffect.Exposed, seconds);
        enemy.Guard.Break();
    }
}
