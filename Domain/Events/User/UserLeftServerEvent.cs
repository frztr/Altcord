using Domain.Aggregates.ServerAggregate;
using Domain.Aggregates.UserAggregate;
using Domain.Events;

public class UserLeftServerEvent(
    UserId userId,
    ServerId serverId
) : IDomainEvent
{}