using Domain.Aggregates.Group;
using Domain.Aggregates.User;

namespace Domain.Events.Group;

public sealed record GroupMemberLeftEvent(
    GroupId GroupId,
    UserId LeftUserId
) : IDomainEvent;
