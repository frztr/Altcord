using Domain.Aggregates.MessageAggregate;
using Domain.Aggregates.TextChannelAggregate;
using Domain.Aggregates.UserAggregate;

namespace Domain.Events;

public class TextChannelMessageSentEvent : IDomainEvent
{
    public TextChannelId ChannelId { get; set; }

    public UserId UserId { get; set; }

    public string Text { get; set; }

    public List<MessageAttachment> Attachments { get; set; }

    public TextChannelMessageSentEvent(
        TextChannelId channelId,
        UserId userId,
        string text = "",
        List<MessageAttachment> attachments = null
    )
    {
        this.ChannelId = channelId;
        this.UserId = userId;
        this.Text = text;
        this.Attachments = attachments;
    }
}