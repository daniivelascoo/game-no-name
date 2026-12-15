using LaUltimaLlama.Domain.Shared;

namespace LaUltimaLlama.Application.Ports;

/// <summary>Canal de eventos del dominio hacia la presentación.</summary>
public interface IEventBus
{
    void Publish(IDomainEvent domainEvent);
    IDisposable Subscribe<TEvent>(Action<TEvent> handler) where TEvent : IDomainEvent;
}

public interface IClock
{
    DateTimeOffset Now { get; }
}
