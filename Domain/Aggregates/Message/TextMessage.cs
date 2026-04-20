using Domain.Aggregates.Chat;
using Domain.Aggregates.User;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Aggregates.Message;

/// <summary>
/// Текстовое сообщение
/// </summary>
public class TextMessage : Message
{
    /// <summary>
    /// Текст сообщения
    /// </summary>
    public string Text { get; private set; }

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id">Идентификатор</param>
    /// <param name="chatId">Идентификатор чата</param>
    /// <param name="from">Идентификатор отправителя</param>
    /// <param name="text"><see cref="Text">Текст сообщения</see></param>
    /// <param name="dateTimeSent">дата и время отправки сообщения</param>
    /// <param name="isDeleted">удалено ли сообщение</param>
    private TextMessage(MessageId id, IChatId chatId, UserId from, string text, DateTime dateTimeSent, bool isDeleted) : base(id, chatId, from, dateTimeSent, isDeleted)
    {
        Text = text;
    }

    /// <summary>
    /// Изменить текст сообщения
    /// </summary>
    /// <param name="text">новый текст сообщения</param>
    /// <returns><see cref="Text">Результат изменения текста</see></returns>
    public Result SetText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var validation = ValidateText(text);
        if (validation.IsFailure)
            return validation;
        Text = text;
        return Result.Success();
    }

    /// <summary>
    /// Валидация текста сообщения
    /// </summary>
    /// <param name="text">текст сообщения</param>
    /// <returns><see cref="Result">Результат валидации</see></returns>
    private static Result ValidateText(string text)
    {
        var notNullResult = new NotNullOrWhiteSpaceSpecification("Текст сообщения").Validate(text);
        if (notNullResult.IsFailure)
            return notNullResult;
        if (text.Length > 1000)
            return Result.Failure("Длина сообщения не может превышать 1000 символов.");
        return Result.Success();
    }

    /// <summary>
    /// Создание текстового сообщения
    /// </summary>
    /// <param name="id">Идентификатор сообщения</param>
    /// <param name="chatId">Идентификатор чата</param>
    /// <param name="from">Идентификатор отправителя</param>
    /// <param name="text">Текст сообщения</param>
    /// <param name="dateTimeSent">Дата и время отправки сообщения</param>
    /// <param name="isDeleted">удалено ли сообщение</param>
    /// <returns>Результат создания текстового сообщения</returns>
    public static Result<TextMessage> Create(
        MessageId id,
        IChatId chatId,
        UserId from,
        string text,
        DateTime dateTimeSent,
        bool isDeleted = false
    )
    {
        var result = new List<Func<Result>>
        {
            () => ValidateMessageProps(id, chatId, from),
            () => ValidateText(text)
        }.GetResultOrFirstFailure();
        if (result.IsFailure)
            return Result<TextMessage>.Failure(result.Error);

        var textMessage = new TextMessage(id, chatId, from, text, dateTimeSent, isDeleted);
        return Result<TextMessage>.Success(textMessage);
    }
}
