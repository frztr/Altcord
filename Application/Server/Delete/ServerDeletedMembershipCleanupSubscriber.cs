using Domain;
using Domain.Events.Server;

namespace ApplicationLayer.Server.Delete;

public sealed class ServerDeletedMembershipCleanupSubscriber(
    IServerMembershipCleanupRunner cleanupRunner
) : ISubscriber<ServerDeletedEvent>
{
    public Task Handle(ServerDeletedEvent @event)
    {
        cleanupRunner.Start(@event.ServerId);
        return Task.CompletedTask;
    }
}