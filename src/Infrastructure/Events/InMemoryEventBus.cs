using LaUltimaLlama.Application.Ports;
using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Infrastructure.Events;

public sealed class InMemoryEventBus : IEventBus
{
    private readonly List<(Type Type, Action<IDomainEvent> Handler)> _handlers = [];

    public void Publish(IDomainEvent domainEvent)
    {
        foreach (var (type, handler) in _handlers.ToList())
        {
            if (type.IsInstanceOfType(domainEvent)) handler(domainEvent);
        }
    }

    public IDisposable Subscribe<TEvent>(Action<TEvent> handler) where TEvent : IDomainEvent
    {
        var entry = (typeof(TEvent), (Action<IDomainEvent>)(e => handler((TEvent)e)));
        _handlers.Add(entry);
        return new Subscription(() => _handlers.Remove(entry));
    }

    private sealed class Subscription(Action dispose) : IDisposable
    {
        public void Dispose() => dispose();
    }
}

public sealed class SystemClock : IClock
{
    public DateTimeOffset Now => DateTimeOffset.UtcNow;
}
