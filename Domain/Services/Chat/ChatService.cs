using Domain.Aggregates.Chat;
using Domain.Aggregates.Message;
using Domain.Aggregates.User;
using Domain.Events.Chat;
using Domain.Repositories;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Services.Chat;

/// <summary>
/// Сервис для управления чатами
/// </summary>
public class ChatService(IMessageRepository messageRepository, IDomainEventSink domainEventSink)
{
    /// <summary>
    /// Добавление сообщений в чат
    /// </summary>
    /// <param name="from">отправитель сообщения</param>
    /// <param name="chat">чат</param>
    /// <param name="text">текст сообщения</param>
    /// <param name="attachments">список вложений</param>
    /// <returns>результат отправки сообщений</returns>
    public Result<List<IResult<Message>>> AddMessagesToChat(UserId from, IChat chat, string text = "",
        List<MessageAttachment>? attachments = null)
    {
        ArgumentNullException.ThrowIfNull(chat);

        List<IResult<Message>> messageResults = [];

        if (!string.IsNullOrWhiteSpace(text))
        {
            IResult<TextMessage> createTextResult = TextMessage.Create(
                messageRepository.GetNextId(),
                chat.ChatId,
                from,
                text,
                DateTime.UtcNow
            );

            messageResults.Add(createTextResult);

            if (createTextResult.IsSuccess)
            {
                domainEventSink.Enqueue(ToSentEvent(createTextResult.Value));
            }
        }

        if (attachments is not null)
        {
            List<MessageAttachment> images = attachments.Where(x => x.Type == MessageAttachmentType.Image).ToList();
            List<MessageAttachment> files = attachments.Where(x => x.Type == MessageAttachmentType.File).ToList();

            while (images.Count > 0)
            {
                List<MessageAttachment> firstImages = images.Take(10).ToList();
                firstImages.ForEach(x => images.Remove(x));

                IResult<ImageMessage> createImageResult = ImageMessage.Create(
                    messageRepository.GetNextId(),
                    chat.ChatId,
                    from,
                    DateTime.UtcNow,
                    firstImages
                );

                messageResults.Add(createImageResult);

                if (createImageResult.IsSuccess)
                {
                    domainEventSink.Enqueue(ToSentEvent(createImageResult.Value));
                }
            }

            while (files.Count > 0)
            {
                List<MessageAttachment> firstFiles = files.Take(5).ToList();
                firstFiles.ForEach(x => files.Remove(x));

                IResult<FileMessage> createFileResult = FileMessage.Create(
                    messageRepository.GetNextId(),
                    chat.ChatId,
                    from,
                    DateTime.UtcNow,
                    firstFiles
                );

                messageResults.Add(createFileResult);

                if (createFileResult.IsSuccess)
                {
                    domainEventSink.Enqueue(ToSentEvent(createFileResult.Value));
                }
            }
        }

        Result notEmptyCollection = new NotEmptyCollectionSpecification("Сообщение")
            .Validate(messageResults.Where(r => r.IsSuccess).ToList());

        if (notEmptyCollection.IsFailure)
            return Result<List<IResult<Message>>>.Failure(notEmptyCollection.Error);

        return Result<List<IResult<Message>>>.Success(messageResults);
    }

    private ChatMessageSentEvent ToSentEvent(Message message)
    {

        return message switch
        {
            TextMessage m => new ChatMessageSentEvent(
                message.ChatId,
                message.From,
                MessageId: m.Id.Value,
                DateTimeSent: message.DateTimeSent,
                Kind: "text",
                Text: m.Text,
                Attachments: []),

            ImageMessage m => new ChatMessageSentEvent(
                message.ChatId,
                message.From,
                MessageId: m.Id.Value,
                DateTimeSent: message.DateTimeSent,
                Kind: "image",
                Text: null,
                Attachments: MapAttachments(m.Attachments)),

            FileMessage m => new ChatMessageSentEvent(
                message.ChatId,
                message.From,
                MessageId: m.Id.Value,
                DateTimeSent: message.DateTimeSent,
                Kind: "file",
                Text: null,
                Attachments: MapAttachments(m.Attachments)),

            _ => throw new InvalidOperationException($"Unsupported message type: {message.GetType().Name}")
        };
    }

    private IReadOnlyList<ChatMessageSentEventAttachment> MapAttachments(
        IReadOnlyCollection<MessageAttachment> attachments)
    {
        return attachments
            .Select(a => new ChatMessageSentEventAttachment(
                Type: a.Type == MessageAttachmentType.Image ? "image" : "file",
                Src: a.Src,
                Size: a.Size))
            .ToList();
    }
}
