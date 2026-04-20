using Domain.Aggregates.Chat;
using Domain.Aggregates.User;
using Domain.Entities;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Aggregates.Message;

/// <summary>
/// Идентификатор сообщения
/// </summary>
public class MessageId : GuidIdentity
{
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id">Идентификатор</param>
    public MessageId(Guid id) : base(id)
    {
    }
}

/// <summary>
/// Сообщение в чате
/// </summary>
public abstract class Message
{
    /// <summary>
    /// Идентификатор сообщения
    /// </summary>
    public MessageId Id { get; }

    /// <summary>
    /// Дата и время отправки
    /// </summary>
    public DateTime DateTimeSent { get; private set; }

    /// <summary>
    /// Идентификатор отправителя
    /// </summary>
    public UserId From { get; }

    /// <summary>
    /// Идентификатор чата
    /// </summary>
    public IChatId ChatId { get; }

    /// <summary>
    /// Флаг удаления сообщения
    /// </summary>
    public bool IsDeleted { get; private set; }

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id"><see cref="Id">Идентификатор сообщения</see></param>
    /// <param name="chatId"><see cref="ChatId">Идентификатор чата</see></param>
    /// <param name="from"><see cref="From">Идентификатор отправителя</see></param>
    /// <param name="dateTimeSent">дата и время отправки</param>
    /// <param name="isDeleted">удалено ли сообщение</param>
    protected Message(MessageId id, IChatId chatId, UserId from, DateTime dateTimeSent, bool isDeleted = false)
    {
        Id = id;
        ChatId = chatId;
        From = from;
        DateTimeSent = dateTimeSent;
        IsDeleted = isDeleted;
    }

    /// <summary>
    /// Валидация свойств сообщения
    /// </summary>
    /// <param name="id"><see cref="Id">Идентификатор сообщения</see></param>
    /// <param name="chatId"><see cref="ChatId">Идентификатор чата</see></param>
    /// <param name="from"><see cref="From">Идентификатор отправителя</see></param>
    /// <returns><see cref="Result">Результат валидации</see></returns>
    protected static Result ValidateMessageProps(MessageId id, IChatId chatId, UserId from)
    {
        var result = new List<Func<Result>>
        {
            () => new NotNullSpecification("идентификатор сообщения").Validate(id),
            () => new NotNullSpecification("идентификатор отправителя").Validate(from),
            () => new NotNullSpecification("идентификатор чата").Validate(chatId)
        }.GetResultOrFirstFailure();
        if (result.IsFailure)
            return result;
        return Result.Success();
    }

    /// <summary>
    /// Пометить сообщение как удалённое
    /// </summary>
    /// <returns><see cref="Result">Результат операции</see></returns>
    public Result MarkAsDeleted()
    {
        if (IsDeleted)
            return Result.Failure("Сообщение уже удалено.");
        IsDeleted = true;
        return Result.Success();
    }
}
