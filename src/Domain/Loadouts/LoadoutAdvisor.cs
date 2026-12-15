using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Loadouts;

/// <summary>Aviso que muestra la Mesa de Ataques.</summary>
public sealed record LoadoutAdvice(string Message);

/// <summary>Una regla de aviso (especificación). Cada mundo trae las suyas como datos.</summary>
public interface ILoadoutAdviceRule
{
    LoadoutAdvice? Evaluate(IReadOnlyCollection<DamageType> equippedTypes);
}

/// <summary>Avisa si ningún ataque equipado es de un tipo que el mundo necesita.</summary>
public sealed class RequiresDamageTypeRule(DamageType required, string message) : ILoadoutAdviceRule
{
    public LoadoutAdvice? Evaluate(IReadOnlyCollection<DamageType> equippedTypes) =>
        equippedTypes.Contains(required) ? null : new LoadoutAdvice(message);
}

public sealed class LoadoutAdvisor(IEnumerable<ILoadoutAdviceRule> rules)
{
    private readonly IReadOnlyList<ILoadoutAdviceRule> _rules = rules.ToList();

    public IReadOnlyList<LoadoutAdvice> Advise(IReadOnlyCollection<DamageType> equippedTypes) =>
        _rules.Select(r => r.Evaluate(equippedTypes)).OfType<LoadoutAdvice>().ToList();
}
