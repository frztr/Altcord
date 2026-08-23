using Domain.Aggregates.Group;
using Domain.Aggregates.User;

namespace Domain.Events.Group;

/// <summary>
/// Событие добавление пользователя в группу
/// </summary>
/// <param name="GroupId">идентификатор группы</param>
/// <param name="AddedByUserId">идентификатор пользователя, добавившего нового участника группы</param>
/// <param name="AddedUserId">идентификатор нового участника группы</param>
public sealed record GroupMemberAddedEvent(
    GroupId GroupId,
    UserId AddedByUserId,
    UserId AddedUserId
) : IDomainEvent;
