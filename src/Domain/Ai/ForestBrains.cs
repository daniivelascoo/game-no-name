using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Enemies;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Ai;

/// <summary>Brotín: lento y torpe, pero al morir suelta una nube de esporas. Mejor a distancia o con Fuego.</summary>
public sealed class BrotinBrain(int seed) : BrainBase(seed)
{
    public override EnemyIntent Think(Enemy enemy, Perception p)
    {
        if (enemy.IsStunned) return EnemyIntent.Idle("aturdido");
        var near = p.Self.DistanceTo(p.Player) < 110;
        return new(near ? Toward(p, 28) : Wander(p.Dt, 18), "andar", [], 1);
    }

    public override IReadOnlyList<EnemyAction> OnDeath(Enemy enemy, Vec2 position) =>
        [new SporeCloud(position, Radius: 22, Duration: 3, HalfHeartsPerSecond: 1)];
}

/// <summary>Seta Agria: el sombrero para los golpes de frente. Un Impacto frontal la voltea y la deja expuesta.</summary>
public sealed class SetaAgriaBrain(int seed) : BrainBase(seed)
{
    private float _spit = 2f;
    private bool _flipPending;

    public override EnemyIntent Think(Enemy enemy, Perception p)
    {
        if (enemy.IsStunned) return EnemyIntent.Idle("volteada");
        var distance = p.Self.DistanceTo(p.Player);
        var velocity = Toward(p, 22);
        if (distance < 60) velocity = velocity * -1;
        else if (distance < 100) velocity = Vec2.Zero;

        _spit -= p.Dt;
        if (_spit > 0) return new(velocity, "andar", [], 1);
        _spit = 2.5f;
        return new(velocity, "escupir", [new FireProjectile(Facing, 90, 1, DamageType.Poison, "espora")], 1);
    }

    public override IncomingHit ModifyIncoming(Enemy enemy, Hit hit, Vec2 attacker, Vec2 self)
    {
        if (enemy.IsStunned || !IsFromFront(attacker, self)) return new(hit);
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

/// <summary>Rey Moho: se regenera sobre el musgo e invoca Brotines. La Luz expone su núcleo si no pisa musgo.</summary>
public sealed class ReyMohoBrain(int seed) : BrainBase(seed)
{
    private float _summon = 4f;
    private bool _onMoss;

    public override EnemyIntent Think(Enemy enemy, Perception p)
    {
        _onMoss = p.OnMoss;
        if (_onMoss && !enemy.Statuses.Has(StatusEffect.Exposed))
            enemy.Heal(Math.Max(1, (int)(enemy.MaxHealth * 0.04f * p.Dt)));
        if (enemy.IsStunned) return EnemyIntent.Idle("aturdido");

        _summon -= p.Dt;
        var actions = new List<EnemyAction>();
        if (_summon <= 0 && p.MinionsAlive < 3)
        {
            _summon = 8f;
            actions.Add(new SpawnMinions(new EnemyFamilyId("setas"), Math.Clamp(enemy.Level - 35, 1, 19), 2));
        }
        return new(Toward(p, 16), actions.Count > 0 ? "invocar" : "andar", actions, 2);
    }

    public override IncomingHit ModifyIncoming(Enemy enemy, Hit hit, Vec2 attacker, Vec2 self) =>
        enemy.Statuses.Has(StatusEffect.Exposed) ? new(hit) : new(hit with { Damage = hit.Damage / 2 });

    public override void AfterHit(Enemy enemy, Hit hit, HitOutcome outcome)
    {
        if (hit.Type == DamageType.Light && !_onMoss) enemy.AddStatus(StatusEffect.Exposed, 4);
    }

    public override IReadOnlyList<EnemyAction> OnDeath(Enemy enemy, Vec2 position) =>
        [new SporeCloud(position, Radius: 36, Duration: 4, HalfHeartsPerSecond: 1)];
}

/// <summary>Escarabajo Verde: inmune a Corte. Un Impacto lo voltea y queda expuesto.</summary>
public sealed class EscarabajoVerdeBrain(int seed) : BrainBase(seed)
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
    }
}

/// <summary>Escarabajo Cornudo: avisa y embiste en línea recta. Si choca contra un muro queda aturdido.</summary>
public sealed class CornudoBrain(int seed) : BrainBase(seed)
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
}

/// <summary>
/// Escarabajo Rúnico: su runa refleja un elemento que cambia cada 6 s. La Perforación rompe la runa 5 s
/// y lo deja sin guardia.
/// </summary>
public sealed class RunicoBrain(int seed) : BrainBase(seed)
{
    private static readonly DamageType[] Cycle = [DamageType.Fire, DamageType.Frost, DamageType.Lightning, DamageType.Light];

    private int _rune;
    private float _runeTimer = 6f;
    private float _brokenFor;
    private float _bolt = 3f;
    private bool _breakPending;

    public DamageType RuneElement => Cycle[_rune];
    public bool RuneIntact => _brokenFor <= 0;

    public override EnemyIntent Think(Enemy enemy, Perception p)
    {
        if (_brokenFor > 0) _brokenFor -= p.Dt;
        else
        {
            _runeTimer -= p.Dt;
            if (_runeTimer <= 0)
            {
                _runeTimer = 6f;
                _rune = (_rune + 1) % Cycle.Length;
            }
        }
        if (enemy.IsStunned) return EnemyIntent.Idle("aturdido");

        _bolt -= p.Dt;
        var velocity = Toward(p, 20);
        if (_bolt > 0 || !RuneIntact) return new(velocity, "andar", [], 2);
        _bolt = 3f;
        return new(velocity, "lanzar", [new FireProjectile(Facing, 80, 1, RuneElement, "runa")], 2);
    }

    public override IncomingHit ModifyIncoming(Enemy enemy, Hit hit, Vec2 attacker, Vec2 self)
    {
        if (RuneIntact && hit.Type == DamageType.Pierce) _breakPending = true;
        if (RuneIntact && hit.Type == RuneElement) return new(hit with { Damage = 0, GuardDamage = 0 }, Reflected: true);
        return new(hit);
    }

    public override void AfterHit(Enemy enemy, Hit hit, HitOutcome outcome)
    {
        if (!_breakPending) return;
        _breakPending = false;
        _brokenFor = 5f;
        enemy.Guard.Break();
        enemy.AddStatus(StatusEffect.Exposed, 5);
    }
}
