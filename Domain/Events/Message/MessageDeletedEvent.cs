using Domain.Aggregates.Chat;
using Domain.Aggregates.Message;

namespace Domain.Events.Message;

/// <summary>
/// Событие удаления сообщения
/// </summary>
/// <param name="MessageId">Идентификатор сообщения</param>
/// <param name="ChatId">Идентификатор чата</param>
public record MessageDeletedEvent(MessageId MessageId, IChatId ChatId) : IDomainEvent;
