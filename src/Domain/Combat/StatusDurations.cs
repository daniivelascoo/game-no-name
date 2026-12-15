using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Combat;

/// <summary>Cuánto dura cada estado, en segundos. «null» = hasta que algo lo quite.</summary>
public static class StatusDurations
{
    public static float? For(StatusEffect effect) => effect switch
    {
        StatusEffect.Wet => 6f,
        StatusEffect.Frozen => 3f,
        StatusEffect.Oiled => 8f,
        StatusEffect.Poisoned => 5f,
        StatusEffect.Brittle => 10f,
        StatusEffect.Exposed => 4f,
        StatusEffect.Electrocuted => 0.5f,
        StatusEffect.Stunned => 2f,
        StatusEffect.Overheated or StatusEffect.ShadowVeil => null,
        _ => null,
    };

    /// <summary>Segundos que la guardia queda rota antes de recuperarse.</summary>
    public const float GuardBreakWindow = 4f;

    /// <summary>Daño por segundo del veneno.</summary>
    public const int PoisonPerSecond = 3;
}
