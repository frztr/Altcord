using Domain.Aggregates.Server;
using Domain.Aggregates.User;

namespace Domain.Events.User;

/// <summary>
/// Событие отключения пользователя от сервера
/// </summary>
/// <param name="UserId">идентификатор пользователя</param>
/// <param name="ServerId">идентификатор сервера</param>
public record UserLeftServerEvent(
    UserId UserId,
    ServerId ServerId
) : IDomainEvent
{
}