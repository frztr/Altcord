using Domain.Aggregates.Group;
using Domain.Aggregates.User;

namespace Domain.Events.Group;

/// <summary>
/// Событие создания группы
/// </summary>
/// <param name="GroupId">идентификатор группы</param>
/// <param name="CreatedBy">идентификатор создателя группы</param>
/// <param name="MemberIds">список идентификаторов пользователей группы</param>
public sealed record GroupCreatedEvent(
    GroupId GroupId,
    UserId CreatedBy,
    IReadOnlyList<UserId> MemberIds
) : IDomainEvent;
