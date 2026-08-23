namespace Domain.Services.Chat;

/// <summary>
/// Вложение сообщения в событии отправки сообщения.
/// </summary>
/// <param name="Type">тип вложения</param>
/// <param name="Src">ссылка на файл</param>
/// <param name="Size">размер файла</param>
public sealed record ChatMessageSentEventAttachment(
    string Type,
    string Src,
    int Size
);
