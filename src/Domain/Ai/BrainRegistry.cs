namespace LaUltimaLlama.Domain.Ai;

/// <summary>
/// Crea el comportamiento de cada forma a partir del nombre que trae en sus datos («behaviourId»).
/// Para un comportamiento nuevo basta con registrarlo aquí o desde fuera con <see cref="Register"/>.
/// </summary>
public sealed class BrainRegistry
{
    private readonly Dictionary<string, Func<int, IEnemyBrain>> _factories = [];

    public static BrainRegistry Default()
    {
        var registry = new BrainRegistry();
        registry.Register("explota_al_morir", seed => new BrotinBrain(seed));
        registry.Register("bloquea_de_frente", seed => new SetaAgriaBrain(seed));
        registry.Register("regenera_en_moho", seed => new ReyMohoBrain(seed));
        registry.Register("voltear_para_exponer", seed => new EscarabajoVerdeBrain(seed));
        registry.Register("embiste", seed => new CornudoBrain(seed));
        registry.Register("runa_refleja", seed => new RunicoBrain(seed));
        registry.Register("guardian_musgoso", seed => new GuardianBrain(seed));
        return registry;
    }

    public void Register(string behaviourId, Func<int, IEnemyBrain> factory) => _factories[behaviourId] = factory;

    public bool Has(string behaviourId) => _factories.ContainsKey(behaviourId);

    public IEnemyBrain Create(string behaviourId, int seed) =>
        _factories.TryGetValue(behaviourId, out var factory)
            ? factory(seed)
            : throw new KeyNotFoundException($"No hay comportamiento registrado con el nombre «{behaviourId}».");
}
