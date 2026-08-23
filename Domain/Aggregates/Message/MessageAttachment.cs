using Domain.Specifications;
using Domain.Utils;

namespace Domain.Aggregates.Message;

/// <summary>
/// Тип вложения сообщения
/// </summary>
public enum MessageAttachmentType
{
    /// <summary>
    /// Изображение
    /// </summary>
    Image,
    /// <summary>
    /// Файл
    /// </summary>
    File
}

/// <summary>
/// Вложение сообщения
/// </summary>
public class MessageAttachment
{
    /// <summary>
    /// Тип вложения
    /// </summary>
    public MessageAttachmentType Type { get; }

    /// <summary>
    /// Ссылка на файл
    /// </summary>
    public string Src { get; }

    /// <summary>
    /// Размер файла
    /// </summary>
    public int Size { get; }

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="type"><see cref="Type">Тип вложения</see></param>
    /// <param name="src"><see cref="Src">Ссылка на файл</see></param>
    /// <param name="size"><see cref="Size">Размер файла</see></param>
    private MessageAttachment(
        MessageAttachmentType type,
        string src,
        int size
    )
    {
        Type = type;
        Src = src;
        Size = size;
    }

    /// <summary>
    /// Валидация размера файла вложения
    /// </summary>
    /// <param name="size">размер файла</param>
    /// <returns><see cref="Result">Результат валидации</see></returns>
    private static Result ValidateSize(int size)
    {
        if (size <= 0)
            return Result.Failure("Размер файла не может быть равен или менее нуля.");
        if (size > 100 * 1024 * 1024)
            return Result.Failure("Размер файла не может превышать 100Мбайт.");
        return Result.Success();
    }

    /// <summary>
    /// Создать вложение для сообщения
    /// </summary>
    /// <param name="type"><see cref="Type">Тип вложения</see></param>
    /// <param name="src"><see cref="Src">Ссылка на файл</see></param>
    /// <param name="size"><see cref="Size">Размер файла</see></param>
    /// <returns>Результат создания вложения</returns>
    public static Result<MessageAttachment> Create(
        MessageAttachmentType type,
        string src,
        int size)
    {
        var validationResult = new List<Func<Result>>
        {
            () => new NotNullOrWhiteSpaceSpecification("Путь к файлу").Validate(src),
            () => ValidateSize(size)
        }.GetResultOrFirstFailure();
        if (validationResult.IsFailure)
            return Result<MessageAttachment>.Failure(validationResult.Error);

        var messageAttachment = new MessageAttachment(type, src, size);
        return Result<MessageAttachment>.Success(messageAttachment);
    }
}
