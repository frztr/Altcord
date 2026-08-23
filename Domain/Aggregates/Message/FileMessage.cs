using Domain.Aggregates.Chat;
using Domain.Aggregates.User;
using Domain.Utils;

namespace Domain.Aggregates.Message;

/// <summary>
/// Сообщение с файлами
/// </summary>
public class FileMessage : AttachmentMessage
{
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id">Идентификатор сообщения</param>
    /// <param name="chatId">Идентификатор чата</param>
    /// <param name="from">Идентификатор отправителя</param>
    /// <param name="attachments">Список файлов</param>
    /// <param name="dateTimeSent">дата и время отправки сообщения</param>
    /// <param name="isDeleted">удалено ли сообщение</param>
    private FileMessage(MessageId id, IChatId chatId, UserId from, List<MessageAttachment> attachments,
        DateTime dateTimeSent, bool isDeleted) : base(id,
        chatId, from, attachments, dateTimeSent, isDeleted)
    {
    }

    /// <summary>
    /// Валидация списка вложений <see cref="FileMessage"/>
    /// </summary>
    /// <param name="list">список вложений</param>
    /// <returns><see cref="Result">Результат валидации</see></returns>
    private static Result ValidateFileMessageAttachments(List<MessageAttachment> list)
    {
        ArgumentNullException.ThrowIfNull(list);
        var types = list.Select(x => x.Type).Where(x => x != MessageAttachmentType.File).Distinct();
        if (types.Count() > 0)
            return Result.Failure("Данное сообщение может содержать только файлы.");
        if (list.Count > 5)
            return Result.Failure("Сообщение не может содержать более 5 файлов.");
        return Result.Success();
    }

    /// <summary>
    /// Создание сообщения с файлами
    /// </summary>
    /// <param name="id">Идентификатор</param>
    /// <param name="chatId">Идентификатор чата</param>
    /// <param name="from">Идентификатор отправителя</param>
    /// <param name="dateTimeSent">дата и время отправки</param>
    /// <param name="attachments">Список файлов</param>
    /// <param name="isDeleted">удалено ли сообщение</param>
    /// <returns><see cref="Result">Результат валидации</see></returns>
    public static Result<FileMessage> Create(
        MessageId id,
        IChatId chatId,
        UserId from,
        DateTime dateTimeSent,
        List<MessageAttachment> attachments,
        bool isDeleted = false
    )
    {
        var validationResult = new List<Func<Result>>
        {
            () => ValidateAttachmentMessageProps(id, chatId, from, attachments),
            () => ValidateFileMessageAttachments(attachments)
        }.GetResultOrFirstFailure();
        if (validationResult.IsFailure)
            return Result<FileMessage>.Failure(validationResult.Error);
        var fileMessage = new FileMessage(id, chatId, from, attachments, dateTimeSent, isDeleted);
        return Result<FileMessage>.Success(fileMessage);
    }
}
