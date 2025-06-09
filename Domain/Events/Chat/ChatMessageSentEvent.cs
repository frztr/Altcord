using Domain.Aggregates.ChatAggregate;
using Domain.Aggregates.MessageAggregate;
using Domain.Aggregates.UserAggregate;

namespace Domain.Events;

public class ChatMessageSentEvent : IDomainEvent
{
    public ChatId ChatId { get; set; }

    public UserId UserId { get; set; }

    public string Text { get; set; }

    public List<MessageAttachment> Attachments { get; set; }

    public ChatMessageSentEvent(
        ChatId chatId,
        UserId userId,
        string text = "",
        List<MessageAttachment> attachments = null
    )
    {
        this.ChatId = chatId;
        this.UserId = userId;
        this.Text = text;
        this.Attachments = attachments;
    }
}