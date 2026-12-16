namespace LaUltimaLlama.Domain.Players;

/// <summary>
/// El recurso de un Portador (GDD §3). Cada Portador lo gana y lo gasta a su manera; el resto del juego solo
/// pregunta si puede pagar una habilidad y le avisa de lo que pasa (golpes, movimiento, ascuas…).
/// Strategy: para un recurso nuevo se añade una subclase y se registra en <see cref="ResourceRegistry"/>.
/// </summary>
public abstract class ResourceMeter(float max, float start)
{
    public float Max { get; } = max;
    public float Value { get; protected set; } = Math.Clamp(start, 0, max);
    public float Ratio => Max <= 0 ? 0 : Value / Max;

    public virtual bool CanAfford(int cost) => Value >= cost;

    public virtual void Spend(int cost) => Value = Math.Max(0, Value - cost);

    /// <summary>Multiplicador de daño que da el recurso ahora mismo.</summary>
    public virtual float PowerMultiplier => 1f;

    /// <summary>Medios corazones que el recurso le hace perder al Portador en este paso (la Corrupción).</summary>
    public virtual int Tick(float dt) => 0;

    public virtual void OnHitTaken() { }
    public virtual void OnProjectileAbsorbed() { }
    public virtual void OnDealtHit(bool critical) { }
    public virtual void OnMoved(float distance) { }
    public virtual void OnEmberCollected() { }

    protected void Gain(float amount) => Value = Math.Clamp(Value + amount, 0, Max);
}

/// <summary>Égida (Aegis): la gana al recibir golpes, al absorber proyectiles con el escudo y al golpear.</summary>
public sealed class AegisMeter() : ResourceMeter(100, 30)
{
    public const float PerHitTaken = 25, PerProjectile = 15, PerHitDealt = 4, RegenPerSecond = 2;

    public override int Tick(float dt) { Gain(RegenPerSecond * dt); return 0; }
    public override void OnHitTaken() => Gain(PerHitTaken);
    public override void OnProjectileAbsorbed() => Gain(PerProjectile);
    public override void OnDealtHit(bool critical) => Gain(PerHitDealt);
}

/// <summary>Maná cristalino (Selene): se recarga solo con el tiempo.</summary>
public sealed class CrystalManaMeter() : ResourceMeter(100, 100)
{
    public const float RegenPerSecond = 12;

    public override int Tick(float dt) { Gain(RegenPerSecond * dt); return 0; }
}

/// <summary>
/// Corrupción (Hollow), de alto riesgo: las habilidades la suben en vez de gastarla y baja sola. Siempre se puede
/// lanzar; al máximo pega un 50 % más, pero pierde medio corazón cada <see cref="SelfDamageEvery"/> segundos.
/// </summary>
public sealed class CorruptionMeter() : ResourceMeter(100, 0)
{
    public const float DecayPerSecond = 8, OverloadBonus = 1.5f, SelfDamageEvery = 3;

    private float _selfDamageTimer = SelfDamageEvery;

    public bool IsOverloaded => Value >= Max;

    public override bool CanAfford(int cost) => true;
    public override void Spend(int cost) => Gain(cost);
    public override float PowerMultiplier => IsOverloaded ? OverloadBonus : 1f;

    public override int Tick(float dt)
    {
        if (!IsOverloaded)
        {
            _selfDamageTimer = SelfDamageEvery;
            Gain(-DecayPerSecond * dt);
            return 0;
        }
        _selfDamageTimer -= dt;
        if (_selfDamageTimer > 1e-4f) return 0;
        _selfDamageTimer = SelfDamageEvery;
        Gain(-DecayPerSecond * SelfDamageEvery);
        return 1;
    }
}

/// <summary>Impulso (Wren): lo gana al moverse y cada golpe crítico lo recarga entero. No se recarga quieta.</summary>
public sealed class MomentumMeter() : ResourceMeter(100, 50)
{
    public const float PerPixelMoved = 0.12f;

    public override void OnMoved(float distance) => Gain(Math.Max(0, distance) * PerPixelMoved);
    public override void OnDealtHit(bool critical) { if (critical) Gain(Max); }
}

/// <summary>Ascuas (Ash): las sueltan los enemigos dañados y hay que recogerlas; se recargan muy despacio.</summary>
public sealed class EmberMeter() : ResourceMeter(100, 40)
{
    public const float PerEmber = 10, RegenPerSecond = 2;

    public override int Tick(float dt) { Gain(RegenPerSecond * dt); return 0; }
    public override void OnEmberCollected() => Gain(PerEmber);
}

/// <summary>Crea el recurso de cada Portador a partir del id de sus datos.</summary>
public sealed class ResourceRegistry
{
    private readonly Dictionary<string, Func<ResourceMeter>> _factories = [];

    public static ResourceRegistry Default()
    {
        var registry = new ResourceRegistry();
        registry.Register("egida", () => new AegisMeter());
        registry.Register("mana_cristalino", () => new CrystalManaMeter());
        registry.Register("corrupcion", () => new CorruptionMeter());
        registry.Register("impulso", () => new MomentumMeter());
        registry.Register("ascuas", () => new EmberMeter());
        return registry;
    }

    public void Register(string id, Func<ResourceMeter> factory) => _factories[id] = factory;

    public bool Has(string id) => _factories.ContainsKey(id);

    public ResourceMeter Create(string id) =>
        _factories.TryGetValue(id, out var factory) ? factory() : throw new KeyNotFoundException($"No hay recurso «{id}».");
}
