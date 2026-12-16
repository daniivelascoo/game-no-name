using LaUltimaLlama.Game.Ui;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Game.Combat;

public enum AttackShape
{
    Arc,
    Cone,
    Projectile,
    Nova,

    /// <summary>Sin golpe de área: el efecto lo hace todo (Bastión, Abrigo de brasas).</summary>
    Self,
}

/// <summary>Cómo se ve y qué zona cubre cada ataque. Es presentación: las reglas están en el dominio.</summary>
public sealed record AttackVisual(AttackShape Shape, float Range, float HalfAngleDegrees, float Speed, bool PassesThrough);

public static class AttackVisuals
{
    private static readonly Dictionary<string, AttackVisual> Table = new()
    {
        // Aegis
        ["tajo_luz"] = new(AttackShape.Arc, 22, 60, 0, false),
        ["golpe_escudo"] = new(AttackShape.Arc, 20, 50, 0, false),
        ["embestida_estelar"] = new(AttackShape.Arc, 24, 60, 0, false),
        ["juicio_estelar"] = new(AttackShape.Nova, 56, 180, 0, false),
        ["bastion"] = new(AttackShape.Self, 0, 0, 0, false),
        // Selene
        ["esquirla"] = new(AttackShape.Projectile, 150, 0, 200, false),
        ["prision_cristal"] = new(AttackShape.Nova, 44, 180, 0, false),
        ["lanza_cristal"] = new(AttackShape.Projectile, 180, 0, 240, true),
        ["estallido"] = new(AttackShape.Self, 0, 0, 0, false),
        ["destello_prismatico"] = new(AttackShape.Nova, 54, 180, 0, false),
        // Hollow
        ["orbe_vacio"] = new(AttackShape.Projectile, 150, 0, 120, true),
        ["grieta"] = new(AttackShape.Cone, 48, 30, 0, false),
        ["llama_negra"] = new(AttackShape.Cone, 46, 35, 0, false),
        ["cadenas_vacio"] = new(AttackShape.Projectile, 170, 0, 270, true),
        ["colapso"] = new(AttackShape.Nova, 40, 180, 0, false),
        // Wren
        ["flecha_luz"] = new(AttackShape.Projectile, 190, 0, 300, false),
        ["flecha_helada"] = new(AttackShape.Projectile, 180, 0, 260, false),
        ["lluvia_flechas"] = new(AttackShape.Cone, 70, 40, 0, false),
        ["flecha_ignea"] = new(AttackShape.Projectile, 180, 0, 260, false),
        ["cometa"] = new(AttackShape.Nova, 30, 180, 0, false),
        // Ash
        ["brasa"] = new(AttackShape.Projectile, 140, 0, 180, false),
        ["farol_ardiente"] = new(AttackShape.Nova, 40, 180, 0, false),
        ["humo_venenoso"] = new(AttackShape.Projectile, 110, 0, 120, false),
        ["abrigo_brasas"] = new(AttackShape.Self, 0, 0, 0, false),
        ["luz_farol"] = new(AttackShape.Nova, 60, 180, 0, false),
        // Botín (tarea 04)
        ["tajo"] = new(AttackShape.Arc, 24, 65, 0, false),
        ["volteo"] = new(AttackShape.Arc, 22, 50, 0, false),
        ["lanza_luz"] = new(AttackShape.Projectile, 200, 0, 230, true),
        ["llamarada"] = new(AttackShape.Cone, 46, 32, 0, false),
        ["ventisca"] = new(AttackShape.Projectile, 140, 0, 150, false),
        ["chispa"] = new(AttackShape.Projectile, 170, 0, 270, false),
        ["destello"] = new(AttackShape.Nova, 54, 180, 0, false),
        ["esporas"] = new(AttackShape.Projectile, 110, 0, 120, false),
        ["raices"] = new(AttackShape.Nova, 40, 180, 0, false),
        ["marea"] = new(AttackShape.Cone, 52, 40, 0, false),
    };

    /// <summary>Nombre visible de una habilidad, en el idioma elegido.</summary>
    public static string Name(AttackId id) => Loc.T($"ATTACK_{id.Value.ToUpperInvariant()}");

    public static AttackVisual For(AttackId id) => Table.GetValueOrDefault(id.Value, new AttackVisual(AttackShape.Arc, 22, 60, 0, false));
}
