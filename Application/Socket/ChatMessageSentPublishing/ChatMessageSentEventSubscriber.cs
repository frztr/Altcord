using System.Threading.Channels;
using ApplicationLayer.Chat.Services;
using ApplicationLayer.Files;
using Domain;
using Domain.Aggregates.Chat;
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
        var recipients = await recipientsResolver.ResolveRecipients(chat, CancellationToken.None);
        if (recipients.Count == 0)
            return;
        ChatMessageNotification notification = new(
            RecipientUserIds: recipients.Select(x => x.Value).ToList(),
            @event with { Attachments = await SignAttachmentsAsync(@event.Attachments, CancellationToken.None) }
        );
        await chatMessageNotificationChannel.Writer.WriteAsync(notification, CancellationToken.None);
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