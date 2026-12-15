using LaUltimaLlama.Application.Ports;

namespace LaUltimaLlama.Infrastructure.Events;

/// <summary>Semillas aleatorias positivas de hasta 6 cifras, cortas para poder enseñarlas y compartirlas.</summary>
public sealed class RandomSeedSource : ISeedSource
{
    public int NewSeed() => Random.Shared.Next(1, 1_000_000);
}
