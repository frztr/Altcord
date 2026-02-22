using Domain.Aggregates.Chat;

namespace Domain.Events.Chat;

/// <summary>
/// Событие уничтожения чата
/// </summary>
/// <param name="ChatId">идентификатор чата</param>
public record ChatDestroyEvent(IChatId ChatId) : IDomainEvent
{
}