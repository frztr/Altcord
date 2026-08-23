using Domain.Events;

namespace Domain;

/// <summary>
/// Приёмник доменных событий
/// </summary>
public interface IDomainEventSink
{
    /// <summary>
    /// Поставить событие в очередь
    /// </summary>
    /// <param name="event">доменное событие</param>
    void Enqueue(IDomainEvent @event);
}
