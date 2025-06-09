using Domain.Aggregates.ChatAggregate;
using Domain.Aggregates.MessageAggregate;
using Domain.Aggregates.UserAggregate;
using Domain.Events;

public class MessageSentEvent : IDomainEvent
{
    public ChatId ChatId { get; set; }

    public UserId UserId { get; set; }

    public string Text { get; set; }

    public List<MessageAttachment> Attachments { get; set; }

    public MessageSentEvent(
        ChatId chatId,
        UserId user,
        string text
    )
    {
        this.ChatId = chatId;
        this.UserId = user;
        this.Text = text;
    }

    public MessageSentEvent(
        ChatId chatId,
        UserId user,
        List<MessageAttachment> attachments
    )
    {
        this.ChatId = chatId;
        this.UserId = user;
        this.Attachments = attachments;
    }
}