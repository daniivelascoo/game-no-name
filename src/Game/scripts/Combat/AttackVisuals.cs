using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Game.Combat;

public enum AttackShape
{
    Arc,
    Cone,
    Projectile,
    Nova,
}

/// <summary>Cómo se ve y qué zona cubre cada ataque. Es presentación: las reglas están en el dominio.</summary>
public sealed record AttackVisual(AttackShape Shape, float Range, float HalfAngleDegrees, float Speed, bool PassesThrough, string Short);

public static class AttackVisuals
{
    private static readonly Dictionary<string, AttackVisual> Table = new()
    {
        ["baston"] = new(AttackShape.Arc, 18, 55, 0, false, "Bastón"),
        ["tajo"] = new(AttackShape.Arc, 24, 65, 0, false, "Tajo"),
        ["volteo"] = new(AttackShape.Arc, 22, 50, 0, false, "Volteo"),
        ["lanza_luz"] = new(AttackShape.Projectile, 200, 0, 230, true, "Lanza"),
        ["llamarada"] = new(AttackShape.Cone, 46, 32, 0, false, "Llama"),
        ["ventisca"] = new(AttackShape.Projectile, 140, 0, 150, false, "Ventisca"),
        ["chispa"] = new(AttackShape.Projectile, 170, 0, 270, false, "Chispa"),
        ["destello"] = new(AttackShape.Nova, 54, 180, 0, false, "Destello"),
        ["esporas"] = new(AttackShape.Projectile, 110, 0, 120, false, "Esporas"),
        ["raices"] = new(AttackShape.Nova, 40, 180, 0, false, "Raíces"),
        ["marea"] = new(AttackShape.Cone, 52, 40, 0, false, "Marea"),
    };

    public static AttackVisual For(AttackId id) => Table.GetValueOrDefault(id.Value, new AttackVisual(AttackShape.Arc, 22, 60, 0, false, id.Value));
}
