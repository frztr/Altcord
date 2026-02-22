using Domain.Aggregates.Server;

namespace Domain.Events.Server;

/// <summary>
/// Событие удаления сервера
/// </summary>
/// <param name="ServerId">идентификатор сервера</param>
public record ServerDeletedEvent(ServerId ServerId) : IDomainEvent {}