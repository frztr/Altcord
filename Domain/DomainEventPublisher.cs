using Domain.Events;
using Microsoft.Extensions.DependencyInjection;

namespace Domain;

/// <summary>
/// Менеджер публикации доменных событий
/// </summary>
public class DomainEventPublisher
{
    private static IServiceProvider _provider = null!;

    private static bool _initialized;

    /// <summary>
    /// Инициализация менеджера
    /// </summary>
    /// <param name="provider">провайдер сервисов DI</param>
    public static void Init(IServiceProvider provider)
    {
        if (!_initialized)
        {
            _provider = provider;
            _initialized = true;
        }
    }

    /// <summary>
    /// Опубликовать событие в домене
    /// </summary>
    /// <param name="event">событие</param>
    /// <typeparam name="T">тип события</typeparam>
    public static void Publish<T>(T @event) where T : IDomainEvent
    {
        _provider.GetServices<ISubscriber<T>>().ToList().ForEach(x => x.Handle(@event));
    }
}
