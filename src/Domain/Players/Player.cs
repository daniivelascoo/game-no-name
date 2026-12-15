using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Players;

/// <summary>
/// El Portador durante una expedición: corazones (en medios corazones), luz del farol como recurso,
/// invulnerabilidad breve tras un golpe y recargas de los ataques.
/// </summary>
public sealed class Player
{
    public const float InvulnerableAfterHit = 0.9f;
    public const float LightRegenPerSecond = 12f;
    public const float DashCooldown = 0.8f;
    public const float DashInvulnerability = 0.25f;

    private readonly Dictionary<AttackId, float> _cooldowns = [];
    private float _invulnerable;
    private float _dashCooldown;

    public Player(int maxHalfHearts = 6, float maxLight = 100f)
    {
        MaxHalfHearts = maxHalfHearts;
        HalfHearts = maxHalfHearts;
        MaxLight = maxLight;
        Light = maxLight;
    }

    public int MaxHalfHearts { get; }
    public int HalfHearts { get; private set; }
    public float MaxLight { get; }
    public float Light { get; private set; }
    public bool IsDead => HalfHearts <= 0;
    public bool IsInvulnerable => _invulnerable > 0;

    /// <summary>Recibe daño en medios corazones. Devuelve false si estaba invulnerable.</summary>
    public bool TakeHit(int halfHearts)
    {
        if (IsDead || IsInvulnerable || halfHearts <= 0) return false;
        HalfHearts = Math.Max(0, HalfHearts - halfHearts);
        _invulnerable = InvulnerableAfterHit;
        return true;
    }

    public void Heal(int halfHearts) => HalfHearts = Math.Min(MaxHalfHearts, HalfHearts + Math.Max(0, halfHearts));

    public float CooldownLeft(AttackId attack) => _cooldowns.GetValueOrDefault(attack);

    public bool CanUse(IAttack attack) => !IsDead && CooldownLeft(attack.Id) <= 0 && Light >= attack.Cost;

    /// <summary>Gasta luz y pone el ataque en recarga. Devuelve false si no se puede usar ahora.</summary>
    public bool Use(IAttack attack)
    {
        if (!CanUse(attack)) return false;
        Light -= attack.Cost;
        _cooldowns[attack.Id] = (float)attack.Cooldown.TotalSeconds;
        return true;
    }

    public bool TryDash()
    {
        if (IsDead || _dashCooldown > 0) return false;
        _dashCooldown = DashCooldown;
        _invulnerable = Math.Max(_invulnerable, DashInvulnerability);
        return true;
    }

    public void Tick(float dt)
    {
        _invulnerable = Math.Max(0, _invulnerable - dt);
        _dashCooldown = Math.Max(0, _dashCooldown - dt);
        Light = Math.Min(MaxLight, Light + LightRegenPerSecond * dt);
        foreach (var id in _cooldowns.Keys.ToList()) _cooldowns[id] = Math.Max(0, _cooldowns[id] - dt);
    }
}
