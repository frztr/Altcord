using Domain.Aggregates.Chat;
using Domain.Aggregates.User;
using Domain.Services.Chat;

namespace Domain.Events.Chat;

/// <summary>
/// Событие отправленного сообщения
/// </summary>
/// <param name="ChatId">идентификатор чата</param>
/// <param name="UserId">идентификатор пользователя</param>
/// <param name="MessageId">идентификатор сообщения</param>
/// <param name="DateTimeSent">дата и время отправки</param>
/// <param name="Kind">тип сообщения <c>text/image/file</c></param>
/// <param name="Text">текст сообщения</param>
/// <param name="Attachments">список вложений</param>
public sealed record ChatMessageSentEvent(
    IChatId ChatId,
    UserId UserId,
    Guid MessageId,
    DateTime DateTimeSent,
    string Kind,
    string? Text,
    IReadOnlyList<ChatMessageSentEventAttachment> Attachments
) : IDomainEvent;
