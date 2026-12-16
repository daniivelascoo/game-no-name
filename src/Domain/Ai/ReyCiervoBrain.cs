using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Enemies;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Ai;

/// <summary>
/// El Rey Ciervo, jefe del Bosque Umbrío, corrompido por un corazón de cristal del Vacío.
/// Fase 1: embiste y hace brotar raíces bajo el jugador.
/// Fase 2 (por debajo del 66 %): mientras quede una runa encendida apenas recibe daño, e invoca Fatuos.
/// Se vence apagando las runas o golpeando su corazón cuando se prepara para embestir (el aviso lo abre).
/// Fase 3 (por debajo del 33 %): el corazón queda al descubierto (más daño recibido), lluvia de Vacío y
/// embestidas rápidas.
/// </summary>
public sealed class ReyCiervoBrain(int seed) : BrainBase(seed)
{
    private enum Move { Walk, Telegraph, Charge }

    private Move _move = Move.Walk;
    private float _moveTimer = 2f;
    private Vec2 _chargeDirection;
    private float _roots = 1.5f;
    private float _summon = 3f;
    private float _spores = 2f;
    private int _runesLit;

    public int Phase { get; private set; } = 1;

    public override EnemyIntent Think(Enemy enemy, Perception p)
    {
        _runesLit = p.RunesLit;
        var actions = new List<EnemyAction>();

        var phase = enemy.Health > enemy.MaxHealth * 0.66f ? 1 : enemy.Health > enemy.MaxHealth * 0.33f ? 2 : 3;
        if (phase != Phase)
        {
            Phase = phase;
            actions.Add(new BossPhaseChanged(phase));
            if (phase == 3) enemy.AddStatus(StatusEffect.Exposed, 9999);
        }

        if (enemy.IsStunned) return new(Vec2.Zero, "aturdido", actions, 0);

        _roots -= p.Dt;
        if (_roots <= 0 && Phase <= 2)
        {
            _roots = Phase == 1 ? 3f : 3.5f;
            actions.Add(new RootSpikes(p.Player, Delay: 0.8f, Radius: 18, HalfHearts: 2));
        }

        if (Phase == 2)
        {
            _summon -= p.Dt;
            if (_summon <= 0 && p.MinionsAlive < 4)
            {
                _summon = 10f;
                actions.Add(new SpawnMinions(new EnemyFamilyId("fatuos"), Math.Clamp(enemy.Level / 3, 1, 19), 2));
            }
            return ChargeCycle(enemy, p, actions, chargeSpeed: 150, rest: 4.5f);
        }

        if (Phase == 3)
        {
            _spores -= p.Dt;
            if (_spores <= 0)
            {
                _spores = 2f;
                var offset = Vec2.FromAngle((float)(Random.NextDouble() * Math.PI * 2)) * (float)(Random.NextDouble() * 60);
                actions.Add(new SporeCloud(p.Player + offset, Radius: 26, Duration: 4, HalfHeartsPerSecond: 1));
            }
        }

        return ChargeCycle(enemy, p, actions, chargeSpeed: Phase == 3 ? 210 : 160, rest: Phase == 3 ? 2.5f : 4f);
    }

    private EnemyIntent ChargeCycle(Enemy enemy, Perception p, List<EnemyAction> actions, float chargeSpeed, float rest)
    {
        _moveTimer -= p.Dt;
        switch (_move)
        {
            case Move.Walk:
                if (_moveTimer <= 0)
                {
                    _move = Move.Telegraph;
                    _moveTimer = 0.9f;
                    _chargeDirection = (p.Player - p.Self).Normalized;
                    Facing = _chargeDirection;
                    return new(Vec2.Zero, "aviso", actions, 2);
                }
                return new(Toward(p, 22), "andar", actions, 2);

            case Move.Telegraph:
                if (_moveTimer > 0) return new(Vec2.Zero, "aviso", actions, 2);
                _move = Move.Charge;
                _moveTimer = 1.2f;
                return new(_chargeDirection * chargeSpeed, "embestir", actions, 3);

            default:
                if (p.HitWall)
                {
                    enemy.AddStatus(StatusEffect.Stunned, 2f);
                    enemy.Guard.Break();
                    _move = Move.Walk;
                    _moveTimer = rest;
                    return new(Vec2.Zero, "aturdido", actions, 0);
                }
                if (_moveTimer <= 0)
                {
                    _move = Move.Walk;
                    _moveTimer = rest;
                    return new(Vec2.Zero, "andar", actions, 2);
                }
                return new(_chargeDirection * chargeSpeed, "embestir", actions, 3);
        }
    }

    /// <summary>True mientras se prepara para embestir: el corazón se abre y las runas no lo protegen.</summary>
    public bool HeartOpen => _move == Move.Telegraph;

    public override IncomingHit ModifyIncoming(Enemy enemy, Hit hit, Vec2 attacker, Vec2 self) => Phase switch
    {
        2 when _runesLit > 0 && !HeartOpen => new(hit with { Damage = (int)(hit.Damage * 0.1f), GuardDamage = 0 }),
        3 => new(hit with { Damage = (int)(hit.Damage * 1.5f) }),
        _ => new(hit),
    };

    public override IReadOnlyList<EnemyAction> OnDeath(Enemy enemy, Vec2 position) => [];
}
