using Domain.Events;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.DomainEvents;

public sealed class DomainEventDispatchBehavior<TRequest, TResponse>(
    DomainEventCollector collector,
    DomainEventSubscriberDispatcher dispatcher
) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        TResponse response = await next(cancellationToken);
        IReadOnlyList<IDomainEvent> events = collector.Drain();
        if (events.Count == 0)
            return response;
        if (!ShouldDispatchSubscribers(response))
            return response;
        await dispatcher.DispatchAll(events);
        return response;
    }
    
    private static bool ShouldDispatchSubscribers(TResponse response)
    {
        return response switch
        {
            Result r => r.IsSuccess,
            _ => true
        };
    }
}