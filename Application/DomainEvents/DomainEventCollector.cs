using Domain;
using Domain.Events;

namespace ApplicationLayer.DomainEvents;

public sealed class DomainEventCollector : IDomainEventSink
{
    private readonly List<IDomainEvent> _events = new();
    public IReadOnlyList<IDomainEvent> Peek() => _events;
    public IReadOnlyList<IDomainEvent> Drain()
    {
        var copy = _events.ToList();
        _events.Clear();
        return copy;
    }
    public void Enqueue(IDomainEvent @event) => _events.Add(@event);
}