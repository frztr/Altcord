using System.Text.Json;
using Domain.Events;
using Microsoft.Extensions.DependencyInjection;

namespace Domain;

public class DomainEventPublisher
{
    private static IServiceProvider _provider;

    private static bool Initialized = false;

    public static void Init(IServiceProvider provider)
    {
        // if (!Initialized)
        {
            _provider = provider;
            // Initialized = true;
        }
    }
    public static void Run<T>(T _event) where T : IDomainEvent
    {
        _provider.GetServices<IHandler<T>>().ToList().ForEach(x => x.Handle(_event));
    }
}