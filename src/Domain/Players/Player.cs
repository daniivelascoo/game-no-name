using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Players;

/// <summary>
/// El Portador durante una expedición: corazones (en medios corazones), su recurso, invulnerabilidad breve tras
/// un golpe, cargas de esquiva, una salvaguarda que anula el siguiente golpe y las recargas de las habilidades.
/// </summary>
public sealed class Player
{
    public const float InvulnerableAfterHit = 0.9f;
    public const float DashCooldown = 0.8f;
    public const float DashInvulnerability = 0.25f;

    private readonly Dictionary<AttackId, float> _cooldowns = [];
    private float _invulnerable;
    private float _dashRecharge;

    public Player(int maxHalfHearts = 6, ResourceMeter? resource = null, int dashCharges = 1)
    {
        MaxHalfHearts = maxHalfHearts;
        HalfHearts = maxHalfHearts;
        Resource = resource ?? new CrystalManaMeter();
        MaxDashCharges = Math.Max(1, dashCharges);
        DashCharges = MaxDashCharges;
    }

    public int MaxHalfHearts { get; }
    public int HalfHearts { get; private set; }
    public ResourceMeter Resource { get; }
    public int MaxDashCharges { get; }
    public int DashCharges { get; private set; }
    public bool HasWard { get; private set; }
    public bool IsDead => HalfHearts <= 0;
    public bool IsInvulnerable => _invulnerable > 0;

    /// <summary>Recibe daño en medios corazones. Devuelve false si estaba invulnerable o la salvaguarda lo paró.</summary>
    public bool TakeHit(int halfHearts)
    {
        if (IsDead || IsInvulnerable || halfHearts <= 0) return false;
        _invulnerable = InvulnerableAfterHit;
        if (HasWard)
        {
            HasWard = false;
            return false;
        }
        HalfHearts = Math.Max(0, HalfHearts - halfHearts);
        Resource.OnHitTaken();
        return true;
    }

    public void Heal(int halfHearts) => HalfHearts = Math.Min(MaxHalfHearts, HalfHearts + Math.Max(0, halfHearts));

    /// <summary>Salvaguarda (Espíritu protector de Ash): el siguiente golpe no hace daño.</summary>
    public void GrantWard() => HasWard = true;

    public float CooldownLeft(AttackId attack) => _cooldowns.GetValueOrDefault(attack);

    public bool CanUse(IAttack attack) => !IsDead && CooldownLeft(attack.Id) <= 0 && Resource.CanAfford(attack.Cost);

    /// <summary>Paga el recurso y pone la habilidad en recarga. Devuelve false si no se puede usar ahora.</summary>
    public bool Use(IAttack attack)
    {
        if (!CanUse(attack)) return false;
        Resource.Spend(attack.Cost);
        _cooldowns[attack.Id] = (float)attack.Cooldown.TotalSeconds;
        return true;
    }

    /// <summary>Gasta una carga de esquiva. Wren tiene dos (Estela de cometa).</summary>
    public bool TryDash()
    {
        if (IsDead || DashCharges <= 0) return false;
        if (DashCharges == MaxDashCharges) _dashRecharge = DashCooldown;
        DashCharges--;
        _invulnerable = Math.Max(_invulnerable, DashInvulnerability);
        return true;
    }

    public void Tick(float dt)
    {
        _invulnerable = Math.Max(0, _invulnerable - dt);
        if (DashCharges < MaxDashCharges)
        {
            _dashRecharge -= dt;
            if (_dashRecharge <= 0)
            {
                DashCharges++;
                _dashRecharge = DashCooldown;
            }
        }
        var selfDamage = Resource.Tick(dt);
        if (selfDamage > 0 && !IsDead) HalfHearts = Math.Max(0, HalfHearts - selfDamage);
        foreach (var id in _cooldowns.Keys.ToList()) _cooldowns[id] = Math.Max(0, _cooldowns[id] - dt);
    }
}
