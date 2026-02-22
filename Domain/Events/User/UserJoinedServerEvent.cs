using Domain.Aggregates.Server;
using Domain.Aggregates.User;

namespace Domain.Events.User;

/// <summary>
/// Событие присоединения пользователя к серверу
/// </summary>
/// <param name="UserId">идентификатор пользователя</param>
/// <param name="ServerId">идентификатор сервера</param>
public record UserJoinedServerEvent(
    UserId UserId,
    ServerId ServerId) : IDomainEvent {}