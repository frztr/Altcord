using Domain.Events;

namespace Domain;

public interface IDomainEventSink
{
    void Enqueue(IDomainEvent @event);
}
