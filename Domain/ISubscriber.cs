using Domain.Events;

namespace Domain;

/// <summary>
/// Интерфейс подписчика на событие
/// </summary>
/// <typeparam name="T">тип события</typeparam>
public interface ISubscriber<in T> where T : IDomainEvent
{
    /// <summary>
    /// Обработать событие
    /// </summary>
    /// <param name="event">доменное событие</param>
    public Task Handle(T @event);
}
