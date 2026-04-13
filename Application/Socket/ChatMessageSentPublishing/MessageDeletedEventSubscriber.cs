using System.Threading.Channels;
using ApplicationLayer.Chat.Auth;
using ApplicationLayer.Chat.Services;
using Domain;
using Domain.Aggregates.Chat;
using Domain.Aggregates.User;
using Domain.Events.Message;
using Domain.Repositories;

namespace ApplicationLayer.Socket.ChatMessageSentPublishing;

public sealed class MessageDeletedEventSubscriber(
    IChatRepository chatRepository,
    IChatRecipientsResolver recipientsResolver,
    Channel<ChatMessageDeletedNotification> chatMessageDeletedChannel
) : ISubscriber<MessageDeletedEvent>
{
    public async Task Handle(MessageDeletedEvent @event)
    {
        IChat chat = chatRepository.GetById(@event.ChatId);
        await foreach (IReadOnlyList<UserId> batch in recipientsResolver.EnumerateRecipientBatchesAsync(
                           chat, CancellationToken.None))
        {
            if (batch.Count == 0)
                continue;
            await chatMessageDeletedChannel.Writer.WriteAsync(
                new ChatMessageDeletedNotification(
                    batch.Select(x => x.Value).ToList(),
                    @event),
                CancellationToken.None);
        }
    }
}