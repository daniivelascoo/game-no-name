using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Game.Combat;

public enum AttackShape
{
    Arc,
    Cone,
    Projectile,
    Nova,

    /// <summary>Sin golpe de área: el efecto lo hace todo (Bastión, Espíritu protector).</summary>
    Self,
}

/// <summary>Cómo se ve y qué zona cubre cada ataque. Es presentación: las reglas están en el dominio.</summary>
public sealed record AttackVisual(AttackShape Shape, float Range, float HalfAngleDegrees, float Speed, bool PassesThrough, string Short);

public static class AttackVisuals
{
    private static readonly Dictionary<string, AttackVisual> Table = new()
    {
        // Aegis
        ["tajo_luz"] = new(AttackShape.Arc, 22, 60, 0, false, "Tajo"),
        ["golpe_escudo"] = new(AttackShape.Arc, 20, 50, 0, false, "Escudo"),
        ["embestida_estelar"] = new(AttackShape.Arc, 24, 60, 0, false, "Embestida"),
        ["juicio_estelar"] = new(AttackShape.Nova, 56, 180, 0, false, "Juicio"),
        ["bastion"] = new(AttackShape.Self, 0, 0, 0, false, "Bastión"),
        // Selene
        ["esquirla"] = new(AttackShape.Projectile, 150, 0, 200, false, "Esquirla"),
        ["prision_cristal"] = new(AttackShape.Nova, 44, 180, 0, false, "Prisión"),
        ["lanza_cristal"] = new(AttackShape.Projectile, 180, 0, 240, true, "Lanza"),
        ["estallido"] = new(AttackShape.Self, 0, 0, 0, false, "Estallido"),
        ["destello_prismatico"] = new(AttackShape.Nova, 54, 180, 0, false, "Destello"),
        // Hollow
        ["orbe_vacio"] = new(AttackShape.Projectile, 150, 0, 120, true, "Orbe"),
        ["grieta"] = new(AttackShape.Cone, 48, 30, 0, false, "Grieta"),
        ["llama_negra"] = new(AttackShape.Cone, 46, 35, 0, false, "Llama"),
        ["cadenas_vacio"] = new(AttackShape.Projectile, 170, 0, 270, true, "Cadenas"),
        ["colapso"] = new(AttackShape.Nova, 40, 180, 0, false, "Colapso"),
        // Wren
        ["flecha_luz"] = new(AttackShape.Projectile, 190, 0, 300, false, "Flecha"),
        ["flecha_helada"] = new(AttackShape.Projectile, 180, 0, 260, false, "Helada"),
        ["lluvia_flechas"] = new(AttackShape.Cone, 70, 40, 0, false, "Lluvia"),
        ["flecha_ignea"] = new(AttackShape.Projectile, 180, 0, 260, false, "Ígnea"),
        ["cometa"] = new(AttackShape.Nova, 30, 180, 0, false, "Cometa"),
        // Ash
        ["brasa"] = new(AttackShape.Projectile, 140, 0, 180, false, "Brasa"),
        ["farol_ardiente"] = new(AttackShape.Nova, 40, 180, 0, false, "Farol"),
        ["humo_venenoso"] = new(AttackShape.Projectile, 110, 0, 120, false, "Humo"),
        ["espiritu_protector"] = new(AttackShape.Self, 0, 0, 0, false, "Espíritu"),
        ["luz_farol"] = new(AttackShape.Nova, 60, 180, 0, false, "Luz"),
        // Botín (tarea 04)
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
