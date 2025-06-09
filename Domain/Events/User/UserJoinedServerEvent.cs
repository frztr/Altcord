using Domain.Aggregates.ServerAggregate;
using Domain.Aggregates.UserAggregate;

namespace Domain.Events;

public class UserJoinedServerEvent : IDomainEvent
{
    public UserId UserId { get; set; }

    public ServerId ServerId { get; set; }

    public UserJoinedServerEvent(
        UserId userId,
        ServerId serverId
    )
    {
        this.UserId = userId;
        this.ServerId = serverId;
    }
}