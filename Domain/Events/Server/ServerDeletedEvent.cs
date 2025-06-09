using Domain.Aggregates.ServerAggregate;
using Domain.Events;

public class ServerDeletedEvent : IDomainEvent
{
    public ServerId ServerId { get; set; }

    public ServerDeletedEvent(ServerId serverId)
    {
        this.ServerId = serverId;
    }
}