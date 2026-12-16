using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Enemies;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Ai;

// Bestiario del Bosque Umbrío (GDD §6 y decisión D-037): el Vacío corrompe a las criaturas del bosque.
// Cada una tiene al menos dos formas de vencerla (D-023), y las dos están aquí.

/// <summary>
/// Fatuo: fuego fatuo corrupto que flota hacia el jugador y estalla en Vacío al morir.
/// Se vence matándolo a distancia o apagándolo con Hielo: si el golpe final es de Hielo, no estalla.
/// </summary>
public sealed class FatuoBrain(int seed) : BrainBase(seed)
{
    private DamageType? _lastHit;

    public override EnemyIntent Think(Enemy enemy, Perception p)
    {
        if (enemy.IsStunned) return EnemyIntent.Idle("aturdido");
        var near = p.Self.DistanceTo(p.Player) < 120;
        return new(near ? Toward(p, 30) : Wander(p.Dt, 18), "andar", [], 1);
    }

    public override void AfterHit(Enemy enemy, Hit hit, HitOutcome outcome) => _lastHit = hit.Type;

    public override IReadOnlyList<EnemyAction> OnDeath(Enemy enemy, Vec2 position) =>
        _lastHit == DamageType.Frost ? [] : [new SporeCloud(position, Radius: 22, Duration: 3, HalfHeartsPerSecond: 1)];
}

/// <summary>
/// Escarabajo de obsidiana: su caparazón anula el Corte. Se vence volteándolo con Impacto (queda aturdido y
/// expuesto) o con Veneno, que corroe el caparazón: rompe la guardia y lo deja expuesto sin voltearlo.
/// </summary>
public sealed class EscarabajoBrain(int seed) : BrainBase(seed)
{
    public override EnemyIntent Think(Enemy enemy, Perception p)
    {
        if (enemy.IsStunned) return EnemyIntent.Idle("volteado");
        var near = p.Self.DistanceTo(p.Player) < 160;
        return new(near ? Toward(p, 42) : Wander(p.Dt, 20), "andar", [], 1);
    }

    public override void AfterHit(Enemy enemy, Hit hit, HitOutcome outcome)
    {
        if (hit.Type == DamageType.Impact && !enemy.IsStunned) FlipOver(enemy, 3);
        else if (hit.Type == DamageType.Poison)
        {
            enemy.Guard.Break();
            enemy.AddStatus(StatusEffect.Exposed, 3);
        }
    }
}

/// <summary>
/// Corteza hueca: leñador convertido en corteza; su escudo de madera para los golpes de frente y lanza astillas.
/// Se vence rodeándolo y atacando por detrás, o quemando el escudo con Fuego (deja de bloquear para siempre).
/// Un Impacto frontal también lo voltea.
/// </summary>
public sealed class CortezaBrain(int seed) : BrainBase(seed)
{
    private float _splinter = 2f;
    private bool _flipPending;

    public bool ShieldBurned { get; private set; }

    public override EnemyIntent Think(Enemy enemy, Perception p)
    {
        if (enemy.IsStunned) return EnemyIntent.Idle("volteado");
        var distance = p.Self.DistanceTo(p.Player);
        var velocity = Toward(p, 22);
        if (distance < 60) velocity = velocity * -1;
        else if (distance < 100) velocity = Vec2.Zero;

        _splinter -= p.Dt;
        if (_splinter > 0) return new(velocity, "andar", [], 1);
        _splinter = 2.5f;
        return new(velocity, "lanzar", [new FireProjectile(Facing, 90, 1, DamageType.Pierce, "astilla")], 1);
    }

    public override IncomingHit ModifyIncoming(Enemy enemy, Hit hit, Vec2 attacker, Vec2 self)
    {
        if (ShieldBurned || enemy.IsStunned || !IsFromFront(attacker, self)) return new(hit);
        if (hit.Type == DamageType.Fire)
        {
            ShieldBurned = true;
            return new(hit);
        }
        if (hit.Type == DamageType.Impact)
        {
            _flipPending = true;
            return new(hit);
        }
        return new(hit with { Damage = (int)(hit.Damage * 0.15f), GuardDamage = (int)(hit.GuardDamage * 0.3f) });
    }

    public override void AfterHit(Enemy enemy, Hit hit, HitOutcome outcome)
    {
        if (!_flipPending) return;
        _flipPending = false;
        FlipOver(enemy, 3);
    }
}

/// <summary>
/// Jabalí espinoso: avisa y embiste en línea recta. Se vence esquivando para que se estrelle contra un árbol
/// (queda aturdido) o frenándolo en plena carga con Hielo o con Impacto (las Raíces lo son).
/// </summary>
public sealed class JabaliBrain(int seed) : BrainBase(seed)
{
    private enum State { Approach, Telegraph, Charge, Recover }

    private State _state = State.Approach;
    private float _timer;
    private Vec2 _chargeDirection;

    public string CurrentState => _state.ToString();

    public override EnemyIntent Think(Enemy enemy, Perception p)
    {
        if (enemy.IsStunned)
        {
            _state = State.Recover;
            _timer = 0.6f;
            return EnemyIntent.Idle("aturdido");
        }

        _timer -= p.Dt;
        switch (_state)
        {
            case State.Approach:
                if (p.Self.DistanceTo(p.Player) < 130 && _timer <= 0)
                {
                    _state = State.Telegraph;
                    _timer = 0.7f;
                    _chargeDirection = (p.Player - p.Self).Normalized;
                    Facing = _chargeDirection;
                    return EnemyIntent.Idle("aviso");
                }
                return new(Toward(p, 35), "andar", [], 1);

            case State.Telegraph:
                if (_timer > 0) return EnemyIntent.Idle("aviso");
                _state = State.Charge;
                _timer = 1.1f;
                return new(_chargeDirection * 190, "embestir", [], 2);

            case State.Charge:
                if (p.HitWall)
                {
                    FlipOver(enemy, 2.5f);
                    _state = State.Recover;
                    return EnemyIntent.Idle("aturdido");
                }
                if (_timer <= 0)
                {
                    _state = State.Approach;
                    _timer = 1.5f;
                    return EnemyIntent.Idle();
                }
                return new(_chargeDirection * 190, "embestir", [], 2);

            default:
                if (_timer > 0) return EnemyIntent.Idle();
                _state = State.Approach;
                _timer = 1.5f;
                return EnemyIntent.Idle();
        }
    }

    public override void AfterHit(Enemy enemy, Hit hit, HitOutcome outcome)
    {
        if (_state != State.Charge || hit.Type is not (DamageType.Frost or DamageType.Impact)) return;
        FlipOver(enemy, 1.5f);
        _state = State.Recover;
        _timer = 0.6f;
    }
}

/// <summary>
/// Búho rúnico: sus alas de runas reflejan la magia elemental (Fuego, Hielo, Rayo y Veneno) y lanza runas.
/// Se vence con golpes físicos (Corte, Impacto y Perforación no se reflejan) o apagando sus runas con Luz:
/// durante 5 s no refleja nada, pierde la guardia y queda expuesto.
/// </summary>
public sealed class BuhoBrain(int seed) : BrainBase(seed)
{
    private static readonly DamageType[] Reflects = [DamageType.Fire, DamageType.Frost, DamageType.Lightning, DamageType.Poison];

    private float _dimmedFor;
    private float _bolt = 3f;
    private int _boltElement;
    private bool _dimPending;

    public bool RunesLit => _dimmedFor <= 0;

    public override EnemyIntent Think(Enemy enemy, Perception p)
    {
        if (_dimmedFor > 0) _dimmedFor -= p.Dt;
        if (enemy.IsStunned) return EnemyIntent.Idle("aturdido");

        _bolt -= p.Dt;
        var distance = p.Self.DistanceTo(p.Player);
        var velocity = distance > 90 ? Toward(p, 24) : Wander(p.Dt, 16);
        if (_bolt > 0 || !RunesLit) return new(velocity, "volar", [], 1);
        _bolt = 3f;
        _boltElement = (_boltElement + 1) % Reflects.Length;
        Toward(p, 0);
        return new(velocity, "lanzar", [new FireProjectile(Facing, 80, 1, Reflects[_boltElement], "runa")], 1);
    }

    public override IncomingHit ModifyIncoming(Enemy enemy, Hit hit, Vec2 attacker, Vec2 self)
    {
        if (RunesLit && hit.Type == DamageType.Light) _dimPending = true;
        if (RunesLit && Reflects.Contains(hit.Type)) return new(hit with { Damage = 0, GuardDamage = 0 }, Reflected: true);
        return new(hit);
    }

    public override void AfterHit(Enemy enemy, Hit hit, HitOutcome outcome)
    {
        if (!_dimPending) return;
        _dimPending = false;
        _dimmedFor = 5f;
        enemy.Guard.Break();
        enemy.AddStatus(StatusEffect.Exposed, 5);
    }
}

/// <summary>
/// Oso de musgo: mientras pisa musgo se regenera y solo recibe la mitad del daño. Se vence quemando el musgo
/// con Fuego o sacándolo del musgo; fuera de él, la Luz además lo deja expuesto.
/// </summary>
public sealed class OsoBrain(int seed) : BrainBase(seed)
{
    private bool _onMoss;

    public override EnemyIntent Think(Enemy enemy, Perception p)
    {
        _onMoss = p.OnMoss;
        if (_onMoss) enemy.Heal(Math.Max(1, (int)(enemy.MaxHealth * 0.04f * p.Dt)));
        if (enemy.IsStunned) return EnemyIntent.Idle("aturdido");
        return new(Toward(p, 20), "andar", [], 2);
    }

    public override IncomingHit ModifyIncoming(Enemy enemy, Hit hit, Vec2 attacker, Vec2 self) =>
        _onMoss && !enemy.Statuses.Has(StatusEffect.Exposed) ? new(hit with { Damage = hit.Damage / 2 }) : new(hit);

    public override void AfterHit(Enemy enemy, Hit hit, HitOutcome outcome)
    {
        if (hit.Type == DamageType.Light && !_onMoss) enemy.AddStatus(StatusEffect.Exposed, 4);
    }
}
