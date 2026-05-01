using Domain.Aggregates.Group;
using Domain.Aggregates.User;

namespace Domain.Events.Group;

public sealed record GroupMemberAddedEvent(
    GroupId GroupId,
    UserId AddedByUserId,
    UserId AddedUserId
) : IDomainEvent;
