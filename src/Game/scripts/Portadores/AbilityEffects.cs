using Godot;
using LaUltimaLlama.Domain.Characters.Passives;
using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Shared;
using LaUltimaLlama.Game.Actors;
using LaUltimaLlama.Game.Ui;

namespace LaUltimaLlama.Game.Portadores;

/// <summary>
/// Efecto especial de una habilidad (el campo <c>Effect</c> de sus datos). El juego hace siempre el golpe normal
/// de su forma (arco, cono, nova o proyectil); el efecto añade lo propio antes o después. Para uno nuevo se añade
/// una clase y se registra en <see cref="AbilityEffects"/>.
/// </summary>
public interface IAbilityEffect
{
    /// <summary>Antes del golpe: mover al Portador, atraer enemigos…</summary>
    void Before(AbilityUse use) { }

    /// <summary>Cambia el golpe a cada enemigo (detonar marcas).</summary>
    Hit ModifyHit(EnemyNode enemy, Hit hit) => hit;

    /// <summary>Después del golpe: alzar el escudo, sembrar cristales…</summary>
    void After(AbilityUse use) { }
}

public static class AbilityEffects
{
    private sealed class None : IAbilityEffect;

    private static readonly IAbilityEffect Nothing = new None();

    private static readonly Dictionary<string, IAbilityEffect> Table = new()
    {
        ["embestida"] = new Lunge(48),
        ["cometa"] = new CometLeap(),
        ["bastion"] = new RaiseShield(),
        ["siembra"] = new SeedCrystal(),
        ["estallido"] = new BurstCrystals(),
        ["detona"] = new DetonateMarks(),
        ["colapso"] = new Collapse(),
        ["salvaguarda"] = new Ward(),
        ["replanta_farol"] = new ReplantLantern(),
    };

    public static IAbilityEffect For(string? effect) => effect is null ? Nothing : Table.GetValueOrDefault(effect, Nothing);
}

/// <summary>Embestida estelar: Aegis se lanza hacia delante y golpea al llegar.</summary>
public sealed class Lunge(float distance) : IAbilityEffect
{
    public void Before(AbilityUse use) => use.Arena.Hero.Lunge(use.Facing * distance);
}

/// <summary>Cometa: Wren salta hacia delante y deja una estela de Luz que golpea donde cae.</summary>
public sealed class CometLeap : IAbilityEffect
{
    public void Before(AbilityUse use)
    {
        var hero = use.Arena.Hero;
        var from = hero.Position;
        hero.Lunge(use.Facing * 60);
        for (var i = 1; i <= 4; i++)
            use.Arena.Room.Effects.AddChild(new Combat.SwingFx(Combat.AttackShape.Nova, 8, 0, UiStyle.For(DamageType.Light)) { Position = from.Lerp(hero.Position, i / 4f) });
    }
}

/// <summary>Bastión: Aegis alza el escudo 2,5 s (Escudo estelar).</summary>
public sealed class RaiseShield : IAbilityEffect
{
    public const float Seconds = 2.5f;

    public void After(AbilityUse use)
    {
        if (use.Arena.Passive is StarShieldPassive aegis) aegis.Shield.Raise(Seconds);
    }
}

/// <summary>Selene: la habilidad deja un cristal donde acaba (Siembra de cristales).</summary>
public sealed class SeedCrystal : IAbilityEffect
{
    public void After(AbilityUse use)
    {
        if (use.Arena.Passive is not CrystalPassive selene) return;
        var hero = use.Arena.Hero.Position;
        var reach = use.Visual.Shape == Combat.AttackShape.Projectile ? 56 : 0;
        selene.Garden.Seed((hero + use.Facing * reach).ToVec());
        if (use.Visual.Shape == Combat.AttackShape.Nova)
            foreach (var angle in new[] { 0f, 2.1f, 4.2f })
                selene.Garden.Seed((hero + Vector2.FromAngle(angle) * 30).ToVec());
    }
}

/// <summary>Estallido: cada cristal sembrado estalla y golpea alrededor.</summary>
public sealed class BurstCrystals : IAbilityEffect
{
    public void After(AbilityUse use)
    {
        if (use.Arena.Passive is not CrystalPassive selene) return;
        var crystals = selene.Garden.BurstAll();
        if (crystals.Count == 0) use.Arena.Popup(Loc.T("NO_CRYSTALS"), use.Arena.Hero.Position + new Vector2(0, -18), UiStyle.Muted);
        foreach (var crystal in crystals)
            use.Arena.StrikeArea(crystal.ToGodot(), CrystalGarden.BurstRadius, use.Hit, UiStyle.For(DamageType.Frost));
    }
}

/// <summary>Grieta: el golpe detona las marcas del Vacío de cada enemigo.</summary>
public sealed class DetonateMarks : IAbilityEffect
{
    public Hit ModifyHit(EnemyNode enemy, Hit hit) => VoidMarks.Detonate(enemy.Model, hit);
}

/// <summary>Colapso: atrae a los enemigos cercanos hacia Hollow y detona sus marcas. Saca al Oso del musgo.</summary>
public sealed class Collapse : IAbilityEffect
{
    public const float Radius = 80;

    public void Before(AbilityUse use)
    {
        var center = use.Arena.Hero.Position;
        foreach (var enemy in use.Arena.Room.Enemies)
        {
            var offset = center - enemy.Position;
            if (offset.Length() > Radius || enemy.IsBoss) continue;
            enemy.Pull(offset * 0.7f);
        }
    }

    public Hit ModifyHit(EnemyNode enemy, Hit hit) => VoidMarks.Detonate(enemy.Model, hit);
}

/// <summary>Abrigo de brasas: el siguiente golpe que reciba Ash no le hace daño, y cura medio corazón.</summary>
public sealed class Ward : IAbilityEffect
{
    public void After(AbilityUse use)
    {
        use.Arena.Run.Player.GrantWard();
        use.Arena.Run.Player.Heal(1);
        use.Arena.Room.Effects.AddChild(new ShieldRing(new Color("FF9A3A"), 1.2f));
        use.Arena.Popup(Loc.T("WARD"), use.Arena.Hero.Position + new Vector2(0, -18), new Color("FF9A3A"));
    }
}

/// <summary>Luz del farol: Ash vuelve a plantar su farol de campaña a su lado.</summary>
public sealed class ReplantLantern : IAbilityEffect
{
    public void After(AbilityUse use)
    {
        if (use.Arena.Passive is CampLanternPassive ash) ash.Plant(use.Arena.Hero.Position);
    }
}
