using Domain.Aggregates.Group;
using Domain.Aggregates.User;

namespace Domain.Events.Group;

/// <summary>
/// Событие покидания группы пользователем
/// </summary>
/// <param name="GroupId">идентификатор группы</param>
/// <param name="LeftUserId">идентификатор пользователя, покинувшего группу</param>
public sealed record GroupMemberLeftEvent(
    GroupId GroupId,
    UserId LeftUserId
) : IDomainEvent;
