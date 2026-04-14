using Domain.Aggregates.Group;
using Domain.Aggregates.User;

namespace Domain.Events.Group;

public sealed record GroupCreatedEvent(
    GroupId GroupId,
    UserId CreatedBy,
    IReadOnlyList<UserId> MemberIds
) : IDomainEvent;
