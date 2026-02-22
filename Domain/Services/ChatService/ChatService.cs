using Domain.Aggregates.Chat;
using Domain.Aggregates.Message;
using Domain.Aggregates.User;
using Domain.Events.Message;
using Domain.Repositories;
using Domain.Specifications;
using Domain.Utils;
using Microsoft.Extensions.DependencyInjection;

namespace Domain.Services.ChatService;

/// <summary>
/// Сервис для управления чатами
/// </summary>
public class ChatService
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
        var messageResults = new List<IResult<Message>>();
        if (!string.IsNullOrEmpty(text))
        {
            var result = TextMessage.Create(
                DomainRegistry.Provider.GetRequiredService<IMessageRepository>().GetNextId(),
                chat.ChatId,
                from,
                text
            );

            messageResults.Add(result);
        }

        if (attachments != null)
        {
            var images = attachments.Where(x => x.Type == MessageAttachmentType.IMAGE).ToList();
            var files = attachments.Where(x => x.Type == MessageAttachmentType.FILE).ToList();

            while (images.Count > 0)
            {
                var first_images = images.Take(10).ToList();
                first_images.ForEach(x => images.Remove(x));

                var createImageMessageResult = ImageMessage.Create(
                    DomainRegistry.Provider.GetRequiredService<IMessageRepository>().GetNextId(),
                    chat.ChatId,
                    from,
                    first_images
                );
                if (createImageMessageResult.IsFailure)
                {
                    messageResults.Add(createImageMessageResult);
                    continue;
                }

                var _event = new MessageSentEvent(chat.ChatId, from, first_images);
                messageResults.Add(
                    createImageMessageResult
                );
            }

            while (files.Count > 0)
            {
                var first_files = files.Take(5).ToList();
                first_files.ForEach(x => files.Remove(x));

                var createFileMessageResult = FileMessage.Create(
                    DomainRegistry.Provider.GetRequiredService<IMessageRepository>().GetNextId(),
                    chat.ChatId,
                    from,
                    first_files
                );
                messageResults.Add(
                    createFileMessageResult
                );
            }
        }

        var notEmptyCollection = new NotEmptyCollectionSpecification("Сообщение").validate(messageResults
            .Where(result => result.IsSuccess)
            .ToList());
        if (notEmptyCollection.IsFailure)
            return Result<List<IResult<Message>>>.Failure(notEmptyCollection.Error);
        return Result<List<IResult<Message>>>.Success(messageResults);
    }
}
