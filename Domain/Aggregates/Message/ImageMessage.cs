using Domain.Aggregates.Chat;
using Domain.Aggregates.User;
using Domain.Utils;

namespace Domain.Aggregates.Message;

/// <summary>
/// Сообщение с изображениями
/// </summary>
public class ImageMessage : AttachmentMessage
{
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id">Идентификатор</param>
    /// <param name="chatId">Идентификатор чата</param>
    /// <param name="from">Идентификатор отправителя</param>
    /// <param name="attachments">Список изображений</param>
    /// <param name="dateTimeSent">дата и время отправки</param>
    /// <param name="isDeleted">удалено ли сообщение</param>
    private ImageMessage(MessageId id, IChatId chatId, UserId from, List<MessageAttachment> attachments,
        DateTime dateTimeSent,
        bool isDeleted) : base(id,
        chatId, from, attachments, dateTimeSent, isDeleted)
    {
    }

    /// <summary>
    /// Валидация списка изображений
    /// </summary>
    /// <param name="list">список изображений</param>
    /// <returns><see cref="Result">Результат валидации</see></returns>
    private static Result ValidateImageMessageAttachments(List<MessageAttachment> list)
    {
        var types = list.Select(x => x.Type).Where(x => x != MessageAttachmentType.IMAGE).Distinct();
        if (types.Count() > 0)
            return Result.Failure("Данное сообщение может содержать только изображения.");
        if (list.Count > 10)
            return Result.Failure("Сообщение не может содержать более 10 изображений.");
        return Result.Success();
    }

    /// <summary>
    /// Создать сообщение с изображениями
    /// </summary>
    /// <param name="id">Идентификатор сообщения</param>
    /// <param name="chatId">Идентификатор чата</param>
    /// <param name="from">Идентификатор отправителя</param>
    /// <param name="dateTimeSent">дата и время отправки сообщения</param>
    /// <param name="attachments">Список изображений</param>
    /// <param name="isDeleted">удалено ли сообщение</param>
    /// <returns>Результат создания</returns>
    public static Result<ImageMessage> Create(
        MessageId id,
        IChatId chatId,
        UserId from,
        DateTime dateTimeSent,
        List<MessageAttachment> attachments,
        bool isDeleted = false)
    {
        var result = new List<Func<Result>>
        {
            () => ValidateAttachmentMessageProps(id, chatId, from, attachments),
            () => ValidateImageMessageAttachments(attachments)
        }.GetResultOrFirstFailure();
        if (result.IsFailure)
            return Result<ImageMessage>.Failure(result.Error);
        return Result<ImageMessage>.Success(new ImageMessage(id, chatId, from, attachments,
            dateTimeSent, isDeleted));
    }
}
