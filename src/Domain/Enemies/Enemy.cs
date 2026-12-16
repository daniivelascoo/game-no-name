using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Enemies;

/// <summary>Un enemigo en una sala. La etiqueta de nivel que se ve encima sale de <see cref="Level"/>.</summary>
public sealed class Enemy : ICombatTarget
{
    internal Enemy(EnemyFamilyId family, EnemyForm form, int level, int health, GuardMeter guard)
    {
        Family = family;
        Form = form;
        Level = level;
        Health = health;
        MaxHealth = health;
        Guard = guard;
        Statuses = form.InitialStatuses;
    }

    public EnemyFamilyId Family { get; }
    public EnemyForm Form { get; }
    public int Level { get; }
    public int MaxHealth { get; }
    public int Health { get; private set; }
    public GuardMeter Guard { get; }
    public StatusSet Statuses { get; private set; }

    public string Name => Form.Name;
    public Resistances Resistances => Form.Resistances;
    public bool IsDefeated => Health <= 0;

    public void TakeDamage(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        Health = Math.Max(0, Health - amount);
    }

    private readonly Dictionary<StatusEffect, float> _timers = [];
    private float _guardBrokenFor;
    private float _poisonAccumulator;

    /// <summary>Guarda los estados nuevos y arranca su temporizador según <see cref="StatusDurations"/>.</summary>
    public void SetStatuses(StatusSet statuses)
    {
        foreach (var added in statuses.All.Where(e => !Statuses.Has(e)))
        {
            if (StatusDurations.For(added) is { } seconds) _timers[added] = seconds;
        }
        foreach (var removed in Statuses.All.Where(e => !statuses.Has(e))) _timers.Remove(removed);
        Statuses = statuses;
    }

    /// <summary>Alarga o fija la duración de un estado activo (por ejemplo, volteado durante 3 s).</summary>
    public void AddStatus(StatusEffect effect, float seconds)
    {
        SetStatuses(Statuses.With(effect));
        _timers[effect] = seconds;
    }

    public bool IsStunned => Statuses.Has(StatusEffect.Stunned) || Statuses.Has(StatusEffect.Frozen);

    /// <summary>Avanza el tiempo: caducan estados, el veneno hace daño y la guardia rota se recupera.</summary>
    public void Tick(float dt)
    {
        foreach (var effect in _timers.Keys.ToList())
        {
            _timers[effect] -= dt;
            if (_timers[effect] <= 0)
            {
                _timers.Remove(effect);
                Statuses = Statuses.Without(effect);
            }
        }

        if (Statuses.Has(StatusEffect.Poisoned) && !IsDefeated)
        {
            _poisonAccumulator += dt * StatusDurations.PoisonPerSecond;
            var whole = (int)_poisonAccumulator;
            if (whole > 0)
            {
                _poisonAccumulator -= whole;
                TakeDamage(whole);
            }
        }

        if (Guard.IsBroken && Guard.Max > 0)
        {
            _guardBrokenFor += dt;
            if (_guardBrokenFor >= StatusDurations.GuardBreakWindow)
            {
                Guard.Restore();
                _guardBrokenFor = 0;
            }
        }
        else
        {
            _guardBrokenFor = 0;
        }
    }

    /// <summary>Recupera vida (por ejemplo, el Rey Moho sobre el musgo). Nunca supera el máximo.</summary>
    public void Heal(int amount) => Health = Math.Min(MaxHealth, Health + Math.Max(0, amount));

    /// <summary>Marcas del Vacío que lleva (Hollow).</summary>
    public int Marks { get; private set; }

    public void AddMarks(int count, int max) => Marks = Math.Clamp(Marks + count, 0, max);

    public int ConsumeMarks()
    {
        var marks = Marks;
        Marks = 0;
        return marks;
    }
}
