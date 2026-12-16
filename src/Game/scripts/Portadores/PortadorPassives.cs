using Godot;
using LaUltimaLlama.Domain.Characters.Passives;
using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Game.Actors;
using LaUltimaLlama.Game.Ui;

namespace LaUltimaLlama.Game.Portadores;

/// <summary>
/// La pasiva de un Portador en pantalla (GDD §3). Las reglas viven en el dominio
/// (<c>Domain.Characters.Passives</c>); esto las conecta con la sala. Para una pasiva nueva se añade una clase y se
/// registra en <see cref="PortadorPassives"/>.
/// </summary>
public interface IPortadorPassive
{
    /// <summary>Al entrar en una sala nueva (los cristales y las ascuas se quedan en la anterior).</summary>
    void EnterRoom(IPortadorArena arena) { }

    void Tick(IPortadorArena arena, float dt) { }

    /// <summary>Antes de un golpe del Portador. <paramref name="critical"/>: enemigo aturdido o expuesto.</summary>
    Hit BeforeStrike(EnemyNode enemy, Hit hit, bool critical) => hit;

    void AfterStrike(IPortadorArena arena, EnemyNode enemy, int damageDealt) { }

    /// <summary>True si la pasiva se traga un proyectil enemigo que iba a dar al Portador.</summary>
    bool TryAbsorbProjectile(IPortadorArena arena) => false;
}

public static class PortadorPassives
{
    private static readonly Dictionary<string, Func<IPortadorPassive>> Factories = new()
    {
        ["escudo_estelar"] = () => new StarShieldPassive(),
        ["siembra_cristales"] = () => new CrystalPassive(),
        ["marca_vacio"] = () => new VoidMarkPassive(),
        ["estela_cometa"] = () => new CometTrailPassive(),
        ["farol_campana"] = () => new CampLanternPassive(),
    };

    public static IPortadorPassive Create(string passiveId) =>
        Factories.TryGetValue(passiveId, out var factory) ? factory() : throw new KeyNotFoundException($"No hay pasiva «{passiveId}».");
}

/// <summary>Aegis: Bastión alza el escudo, que absorbe proyectiles y potencia el siguiente golpe.</summary>
public sealed class StarShieldPassive : IPortadorPassive
{
    private ShieldRing? _ring;

    public StarShield Shield { get; } = new();

    public void Tick(IPortadorArena arena, float dt)
    {
        Shield.Tick(dt);
        if (Shield.IsRaised && _ring is null)
        {
            _ring = new ShieldRing();
            arena.Room.Effects.AddChild(_ring);
        }
        if (_ring is not null)
        {
            if (!Shield.IsRaised || !GodotObject.IsInstanceValid(_ring)) { if (GodotObject.IsInstanceValid(_ring)) _ring.QueueFree(); _ring = null; }
            else _ring.Position = arena.Hero.Position;
        }
    }

    public void EnterRoom(IPortadorArena arena) => _ring = null;

    public Hit BeforeStrike(EnemyNode enemy, Hit hit, bool critical) =>
        Shield.Shards > 0 ? hit with { Damage = (int)MathF.Round(hit.Damage * Shield.ConsumeBonus()) } : hit;

    public bool TryAbsorbProjectile(IPortadorArena arena)
    {
        if (!Shield.TryAbsorb()) return false;
        arena.Run.Player.Resource.OnProjectileAbsorbed();
        arena.Popup(Loc.T("SHARD", Shield.Shards), arena.Hero.Position + new Vector2(0, -18), new Color("6AE8FF"));
        return true;
    }
}

/// <summary>Selene: los cristales congelan al enemigo que los pisa y Estallido los hace estallar.</summary>
public sealed class CrystalPassive : IPortadorPassive
{
    public CrystalGarden Garden { get; private set; } = new();

    public void EnterRoom(IPortadorArena arena)
    {
        Garden = new CrystalGarden();
        arena.Room.Effects.AddChild(new CrystalsView(this));
    }

    public void Tick(IPortadorArena arena, float dt)
    {
        foreach (var enemy in arena.Room.Enemies.ToList())
        {
            if (enemy.Model.IsDefeated) continue;
            if (Garden.Trigger(enemy.Model, enemy.Position.ToVec(), enemy.Radius) is not null)
                arena.Popup(Loc.T("COMBO_FROZEN"), enemy.Position + new Vector2(0, -enemy.Radius - 10), UiStyle.For(DamageType.Frost));
        }
    }
}

/// <summary>Hollow: cada golpe deja una marca del Vacío; Grieta y Colapso las detonan.</summary>
public sealed class VoidMarkPassive : IPortadorPassive
{
    public void AfterStrike(IPortadorArena arena, EnemyNode enemy, int damageDealt)
    {
        if (!enemy.Model.IsDefeated) VoidMarks.Mark(enemy.Model);
    }
}

/// <summary>Wren: los críticos hacen un 50 % más (la doble esquiva y la recarga del Impulso están en el dominio).</summary>
public sealed class CometTrailPassive : IPortadorPassive
{
    public Hit BeforeStrike(EnemyNode enemy, Hit hit, bool critical) =>
        critical ? hit with { Damage = (int)MathF.Round(hit.Damage * Critical.Bonus) } : hit;
}

/// <summary>
/// Ash: planta su farol al entrar en cada sala (y con Luz del farol); el farol lanza brasas a lo que se acerca.
/// Los enemigos dañados sueltan ascuas que la recargan y, cada 5, la curan.
/// </summary>
public sealed class CampLanternPassive : IPortadorPassive
{
    public const int HitsPerEmber = 2;

    private static readonly AttackDefinition LanternBolt = new(
        new AttackId("brasa"), "ATTACK_BRASA", DamageType.Fire, 5, 2, 0, TimeSpan.Zero);

    private readonly CampLantern _lantern = new();
    private LanternNode? _node;
    private int _hits;

    public void EnterRoom(IPortadorArena arena)
    {
        _node = new LanternNode();
        arena.Room.Effects.AddChild(_node);
        Plant(arena.Hero.Position);
    }

    /// <summary>Planta el farol junto a Ash.</summary>
    public void Plant(Vector2 at)
    {
        if (_node is not null && GodotObject.IsInstanceValid(_node)) _node.Position = at + new Vector2(10, 4);
    }

    public void Tick(IPortadorArena arena, float dt)
    {
        if (_node is null || !GodotObject.IsInstanceValid(_node)) return;
        var target = arena.Room.Enemies.Where(e => !e.Model.IsDefeated).OrderBy(e => e.Position.DistanceTo(_node.Position)).FirstOrDefault();
        var distance = target is null ? float.MaxValue : target.Position.DistanceTo(_node.Position);
        if (_lantern.Tick(dt, distance) && target is not null)
        {
            var from = _node.Position + new Vector2(0, -8);
            arena.ShootHeroProjectile(LanternBolt, new Hit(DamageType.Fire, LanternBolt.Power, LanternBolt.GuardDamage), from, (target.Position - from).Normalized());
        }
    }

    public void AfterStrike(IPortadorArena arena, EnemyNode enemy, int damageDealt)
    {
        if (damageDealt <= 0) return;
        var drops = enemy.Model.IsDefeated ? 2 : (++_hits % HitsPerEmber == 0 ? 1 : 0);
        for (var i = 0; i < drops; i++)
            arena.Room.Effects.AddChild(new EmberPickup(() => arena.Hero.Position, () => Collect(arena)) { Position = enemy.Position + new Vector2(i * 6 - 3, 4) });
    }

    private void Collect(IPortadorArena arena)
    {
        var player = arena.Run.Player;
        player.Resource.OnEmberCollected();
        var heal = _lantern.CollectEmber();
        if (heal <= 0) return;
        player.Heal(heal);
        arena.Popup("+1", arena.Hero.Position + new Vector2(0, -16), new Color("FF9A3A"));
    }
}

internal static class VectorExtensions
{
    public static Vec2 ToVec(this Vector2 v) => new(v.X, v.Y);
    public static Vector2 ToGodot(this Vec2 v) => new(v.X, v.Y);
}
