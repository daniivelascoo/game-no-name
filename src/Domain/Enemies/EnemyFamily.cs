using LaUltimaLlama.Domain.Combat;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Domain.Enemies;

/// <summary>Una forma de una familia, válida para un rango de niveles. Cada forma añade una mecánica.</summary>
public sealed record EnemyForm(
    string Name,
    LevelRange Levels,
    int BaseHealth,
    int HealthPerLevel,
    int BaseGuard,
    int GuardPerLevel,
    Resistances Resistances,
    string BehaviourId,
    StatusSet InitialStatuses);

/// <summary>Familia de enemigos (Setas, Escarabajos…). Sus formas deben cubrir los niveles sin huecos ni solapes.</summary>
public sealed class EnemyFamily
{
    public EnemyFamily(EnemyFamilyId id, string name, IEnumerable<EnemyForm> forms)
    {
        Id = id;
        Name = name;
        Forms = forms.OrderBy(f => f.Levels.Min).ToList();
        if (Forms.Count == 0) throw new ArgumentException("Una familia necesita al menos una forma.", nameof(forms));
        for (var i = 1; i < Forms.Count; i++)
        {
            if (Forms[i].Levels.Min != Forms[i - 1].Levels.Max + 1)
                throw new ArgumentException(
                    $"Las formas de {name} dejan un hueco o se solapan entre {Forms[i - 1].Name} y {Forms[i].Name}.",
                    nameof(forms));
        }
    }

    public EnemyFamilyId Id { get; }
    public string Name { get; }
    public IReadOnlyList<EnemyForm> Forms { get; }
    public LevelRange Levels => new(Forms[0].Levels.Min, Forms[^1].Levels.Max);

    public EnemyForm FormFor(int level) =>
        Forms.FirstOrDefault(f => f.Levels.Contains(level))
        ?? throw new ArgumentOutOfRangeException(nameof(level), level, $"{Name} no tiene forma para el nivel {level}.");

    /// <summary>Crea un enemigo concreto. Dentro de una forma, el nivel sube la vida y la guardia.</summary>
    public Enemy Spawn(int level)
    {
        var form = FormFor(level);
        var steps = level - form.Levels.Min;
        return new Enemy(
            Id,
            form,
            level,
            form.BaseHealth + form.HealthPerLevel * steps,
            new GuardMeter(form.BaseGuard + form.GuardPerLevel * steps));
    }
}
