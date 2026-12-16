using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Enemies;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Characters.Passives;

/// <summary>
/// Escudo estelar (Aegis): con el escudo alzado (Bastión) absorbe proyectiles y los convierte en fragmentos;
/// el siguiente golpe gasta los fragmentos y hace un 40 % más por cada uno.
/// </summary>
public sealed class StarShield
{
    public const int MaxShards = 3;
    public const float BonusPerShard = 0.4f;

    private float _raised;

    public bool IsRaised => _raised > 0;
    public int Shards { get; private set; }

    public void Raise(float seconds) => _raised = Math.Max(_raised, seconds);

    public void Tick(float dt) => _raised = Math.Max(0, _raised - dt);

    /// <summary>Devuelve true si el escudo estaba alzado y se ha tragado el proyectil.</summary>
    public bool TryAbsorb()
    {
        if (!IsRaised) return false;
        Shards = Math.Min(MaxShards, Shards + 1);
        return true;
    }

    public float ConsumeBonus()
    {
        var bonus = 1f + Shards * BonusPerShard;
        Shards = 0;
        return bonus;
    }
}

/// <summary>
/// Marca del Vacío (Hollow): cada golpe suyo deja una marca (hasta 5) y sus habilidades que detonan suman
/// <see cref="DamagePerMark"/> por marca y las borran.
/// </summary>
public static class VoidMarks
{
    public const int Max = 5;
    public const int DamagePerMark = 8;

    public static void Mark(Enemy enemy) => enemy.AddMarks(1, Max);

    public static Hit Detonate(Enemy enemy, Hit hit)
    {
        var marks = enemy.ConsumeMarks();
        return hit with { Damage = hit.Damage + marks * DamagePerMark };
    }
}

/// <summary>
/// Siembra de cristales (Selene): sus habilidades dejan cristales en el suelo (como mucho
/// <see cref="MaxCrystals"/>). Un enemigo que pisa uno se congela; Estallido los hace estallar todos.
/// </summary>
public sealed class CrystalGarden
{
    public const int MaxCrystals = 6;
    public const float FreezeSeconds = 1.5f;
    public const float BurstRadius = 24;

    private readonly List<Vec2> _crystals = [];

    public IReadOnlyList<Vec2> Crystals => _crystals;

    public void Seed(Vec2 at)
    {
        if (_crystals.Count == MaxCrystals) _crystals.RemoveAt(0);
        _crystals.Add(at);
    }

    /// <summary>Si el enemigo pisa un cristal, lo gasta y lo congela. Devuelve el cristal pisado.</summary>
    public Vec2? Trigger(Enemy enemy, Vec2 position, float radius)
    {
        var index = _crystals.FindIndex(c => c.DistanceTo(position) <= radius + 4);
        if (index < 0) return null;
        var crystal = _crystals[index];
        _crystals.RemoveAt(index);
        enemy.AddStatus(StatusEffect.Frozen, FreezeSeconds);
        return crystal;
    }

    /// <summary>Estallido: devuelve dónde estaban los cristales y los quita del suelo.</summary>
    public IReadOnlyList<Vec2> BurstAll()
    {
        var all = _crystals.ToList();
        _crystals.Clear();
        return all;
    }
}

/// <summary>
/// Farol de campaña (Ash): plantado en el suelo, lanza una brasa al enemigo más cercano cada
/// <see cref="AttackEvery"/> segundos si está a su alcance y, cada <see cref="EmbersPerHeal"/> ascuas recogidas,
/// cura medio corazón. Es un farol hecho a mano: Lumen es el único compañero mágico (D-043).
/// </summary>
public sealed class CampLantern
{
    public const float AttackEvery = 1.6f;
    public const float Range = 90;
    public const int EmbersPerHeal = 5;

    private float _cooldown = AttackEvery;
    private int _embers;

    /// <summary>True cuando toca atacar a un enemigo que está a su alcance.</summary>
    public bool Tick(float dt, float nearestEnemyDistance)
    {
        _cooldown = Math.Max(0, _cooldown - dt);
        if (_cooldown > 0 || nearestEnemyDistance > Range) return false;
        _cooldown = AttackEvery;
        return true;
    }

    /// <summary>Recoge una ascua. Devuelve los medios corazones que cura (0 o 1).</summary>
    public int CollectEmber()
    {
        _embers++;
        if (_embers < EmbersPerHeal) return 0;
        _embers = 0;
        return 1;
    }
}

/// <summary>Crítico (Wren): un golpe a un enemigo aturdido, congelado o expuesto. Hace un 50 % más.</summary>
public static class Critical
{
    public const float Bonus = 1.5f;

    public static bool Is(Enemy enemy) => enemy.IsStunned || enemy.Statuses.Has(StatusEffect.Exposed);
}
