using Domain.Events;

namespace Domain;

/// <summary>
/// Интерфейс подписчика на событие
/// </summary>
/// <typeparam name="T">тип события</typeparam>
public interface ISubscriber<in T> where T : IDomainEvent
{
    public void Handle(T @event);
}
