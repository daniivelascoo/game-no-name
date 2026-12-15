namespace LaUltimaLlama.Domain.Combat;

/// <summary>
/// Barra de guardia. Mientras está entera, el objetivo recibe solo una parte del daño.
/// Al romperse queda vulnerable hasta que se recupera.
/// </summary>
public sealed class GuardMeter
{
    public const double GuardedDamageFactor = 0.25;

    public GuardMeter(int max)
    {
        if (max < 0) throw new ArgumentOutOfRangeException(nameof(max));
        Max = max;
        Current = max;
    }

    public int Max { get; }
    public int Current { get; private set; }
    public bool IsBroken => Current == 0;

    /// <summary>Factor de daño que deja pasar la guardia en este momento.</summary>
    public double DamageFactor => IsBroken ? 1.0 : GuardedDamageFactor;

    /// <summary>Resta guardia. Devuelve true solo si este golpe la ha roto.</summary>
    public bool Absorb(int guardDamage)
    {
        if (IsBroken || guardDamage <= 0) return false;
        Current = Math.Max(0, Current - guardDamage);
        return IsBroken;
    }

    /// <summary>Rompe la guardia de golpe (por ejemplo, con «Hecho añicos»). Devuelve true si estaba entera.</summary>
    public bool Break()
    {
        if (IsBroken) return false;
        Current = 0;
        return true;
    }

    public void Restore() => Current = Max;
}
