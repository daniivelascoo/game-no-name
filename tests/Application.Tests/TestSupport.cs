using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Infrastructure.Content;
using LaUltimaLlama.Infrastructure.Events;
using LaUltimaLlama.Infrastructure.Persistence;
using LaUltimaLlama.Infrastructure.Purchases;

namespace LaUltimaLlama.Application.Tests;

/// <summary>Semillas predecibles: 101, 102, 103…</summary>
internal sealed class SequenceSeeds : ISeedSource
{
    private int _next = 100;
    public int NewSeed() => ++_next;
}

internal sealed class FixedClock(DateTimeOffset start) : IClock
{
    public DateTimeOffset Now { get; set; } = start;
}

/// <summary>Monta la aplicación con adaptadores de prueba y un guardado en una carpeta temporal.</summary>
internal sealed class TestGame : IDisposable
{
    public TestGame(FakePurchaseService? store = null)
    {
        Folder = Path.Combine(Path.GetTempPath(), "llama-tests-" + Guid.NewGuid().ToString("N"));
        Saves = new JsonSaveRepository(Folder);
        Store = store ?? new FakePurchaseService();
    }

    public string Folder { get; }
    public JsonSaveRepository Saves { get; }
    public FakePurchaseService Store { get; }
    public FakeTicketIssuer Issuer { get; } = new();
    public PrototypeContent Content { get; } = new();
    public InMemoryEventBus Events { get; } = new();
    public SequenceSeeds Seeds { get; } = new();
    public FixedClock Clock { get; } = new(new DateTimeOffset(2026, 12, 15, 18, 0, 0, TimeSpan.Zero));

    public void Dispose()
    {
        if (Directory.Exists(Folder)) Directory.Delete(Folder, recursive: true);
    }
}
