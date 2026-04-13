using System.Threading.Channels;
using ApplicationLayer.Chat.Services;
using ApplicationLayer.Files;
using Domain;
using Domain.Aggregates.Chat;
using Domain.Aggregates.User;
using Domain.Events.Chat;
using Domain.Repositories;
using Domain.Services.Chat;

namespace ApplicationLayer.Socket.ChatMessageSentPublishing;

public sealed class ChatMessageSentEventSubscriber(
    IChatRepository chatRepository,
    IChatRecipientsResolver recipientsResolver,
    IFileUrlSigner fileUrlSigner,
    Channel<ChatMessageNotification> chatMessageNotificationChannel) : ISubscriber<ChatMessageSentEvent>
{
    public async Task Handle(ChatMessageSentEvent @event)
    {
        IChat chat = chatRepository.GetById(@event.ChatId);
        ChatMessageSentEvent signedEvent = @event with
        {
            Attachments = await SignAttachmentsAsync(@event.Attachments, CancellationToken.None)
        };
        await foreach (IReadOnlyList<UserId> batch in recipientsResolver.EnumerateRecipientBatchesAsync(
                           chat, CancellationToken.None))
        {
            if (batch.Count == 0)
                continue;
            ChatMessageNotification notification = new(
                RecipientUserIds: batch.Select(x => x.Value).ToList(),
                signedEvent);
            await chatMessageNotificationChannel.Writer.WriteAsync(notification, CancellationToken.None);
        }
    }

    private async Task<IReadOnlyList<ChatMessageSentEventAttachment>> SignAttachmentsAsync(
        IReadOnlyList<ChatMessageSentEventAttachment> attachments,
        CancellationToken ct)
    {
        if (attachments.Count == 0)
            return attachments;
        return await Task.WhenAll(attachments.Select(async a =>
            a with { Src = await fileUrlSigner.GetReadUrlAsync(a.Src, ct) }).ToList());
    }
}