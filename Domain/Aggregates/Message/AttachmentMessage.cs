using Domain.Aggregates.Chat;
using Domain.Aggregates.User;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Aggregates.Message;

/// <summary>
/// Сообщение с вложениями
/// </summary>
public abstract class AttachmentMessage : Message
{
    /// <summary>
    /// Вложения
    /// </summary>
    public List<MessageAttachment> Attachments { get; }

    /// <summary>
    /// Конструктор для создания сообщения
    /// </summary>
    /// <param name="id">Идентификатор сообщения</param>
    /// <param name="chatId">Идентификатор чата</param>
    /// <param name="from">Идентификатор сообщения</param>
    /// <param name="attachments">Идентификатор сообщения</param>
    /// <param name="dateTimeSent">дата и время отправки сообщения</param>
    /// <param name="isDeleted">удалено ли сообщение</param>
    protected AttachmentMessage(MessageId id, IChatId chatId, UserId from, List<MessageAttachment> attachments,
        DateTime dateTimeSent, bool isDeleted) : base(
        id, chatId, from, dateTimeSent, isDeleted)
    {
        Attachments = attachments;
    }

    /// <summary>
    /// Валидация вложений сообщения
    /// </summary>
    /// <param name="list">список вложений</param>
    /// <returns>Результат валидации</returns>
    private static Result ValidateAttachmentMessageAttachments(List<MessageAttachment> list)
    {
        var propName = "список вложений";
        var result = new NotEmptyCollectionSpecification(propName).Validate(list);
        if (result.IsFailure)
            return result;
        var types = list.Select(x => x.Type).Distinct();
        if (types.Count() > 1)
            return Result.Failure("Сообщение не может хранить вложения разных типов.");
        return Result.Success();
    }

    /// <summary>
    /// Валидация сообщения с вложениями
    /// </summary>
    /// <param name="id">Идентификатор сообщения</param>
    /// <param name="chatId">Идентификатор чата</param>
    /// <param name="from">Идентификатор пользователя</param>
    /// <param name="attachments">Список вложений</param>
    /// <returns>Результат валидации</returns>
    protected static Result ValidateAttachmentMessageProps(MessageId id, IChatId chatId, UserId from,
        List<MessageAttachment> attachments)
    {
        var result = new List<Func<Result>>
        {
            () => ValidateMessageProps(id, chatId, from),
            () => ValidateAttachmentMessageAttachments(attachments)
        }.GetResultOrFirstFailure();
        if (result.IsFailure)
            return result;
        return Result.Success();
    }
}
