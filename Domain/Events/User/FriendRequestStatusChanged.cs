using Domain.Aggregates.User;

namespace Domain.Events.User;

/// <summary>
/// Статус запроса в друзья
/// </summary>
public enum FriendRequestStatus
{
    /// <summary>
    /// Отправлен
    /// </summary>
    Sent,
    /// <summary>
    /// Принят
    /// </summary>
    Accepted,
    /// <summary>
    /// Отклонен получателем
    /// </summary>
    Declined,
    /// <summary>
    /// Отменен отправителем
    /// </summary>
    Cancelled
}

/// <summary>
/// Событие изменения статуса запроса в друзья
/// </summary>
/// <param name="From">идентификатор отправителя</param>
/// <param name="To">идентификатор получателя запроса</param>
/// <param name="Status">статус запроса</param>
public record FriendRequestStatusChanged(UserId From, UserId To, FriendRequestStatus Status) : IDomainEvent
{}
