using Domain.Aggregates.Chat;
using Domain.Aggregates.Message;
using Domain.Aggregates.User;

namespace Domain.Events.Message;

/// <summary>
/// Событие отправки сообщения сообщения
/// </summary>
public class MessageSentEvent : IDomainEvent
{
    /// <summary>
    /// Идентификатор чата
    /// </summary>
    public IChatId ChatId { get; }

    /// <summary>
    /// Идентификатор пользователя
    /// </summary>
    public UserId UserId { get;  }

    /// <summary>
    /// Текст сообщения
    /// </summary>
    public string? Text { get;  }

    /// <summary>
    /// Список вложений
    /// </summary>
    public List<MessageAttachment>? Attachments { get; }
    
    /// <summary>
    /// Событие отправки текстового сообщения
    /// </summary>
    /// <param name="chatId">идентификатор чата</param>
    /// <param name="user">идентификатор пользователя</param>
    /// <param name="text">текст сообщения</param>
    public MessageSentEvent(
        IChatId chatId,
        UserId user,
        string text
    )
    {
        ChatId = chatId;
        UserId = user;
        Text = text;
    }

    /// <summary>
    /// Событие отправки сообщения
    /// </summary>
    /// <param name="chatId">идентификатор чата</param>
    /// <param name="user">идентификатор пользователя</param>
    /// <param name="attachments">список вложений</param>
    public MessageSentEvent(
        IChatId chatId,
        UserId user,
        List<MessageAttachment> attachments
    )
    {
        ChatId = chatId;
        UserId = user;
        Attachments = attachments;
    }
}