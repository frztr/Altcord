using Domain.Aggregates.Chat;
using Domain.Aggregates.Message;
using Domain.Aggregates.User;

namespace Domain.Events.Chat;

/// <summary>
/// Событие отправки сообщения в чат
/// </summary>
/// <param name="ChatId">идентификатор чата</param>
/// <param name="UserId">идентификатор пользователя</param>
/// <param name="Text">текст сообщения</param>
/// <param name="Attachments">список вложений</param>
public record ChatMessageSentEvent(
    IChatId ChatId,
    UserId UserId,
    string Text = "",
    List<MessageAttachment>? Attachments = null) : IDomainEvent
{
}