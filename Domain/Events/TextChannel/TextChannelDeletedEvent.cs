using Domain.Aggregates.TextChannelAggregate;

namespace Domain.Events;

public class TextChannelDeletedEvent : IDomainEvent
{
    public TextChannelId TextChannelId { get; set; }

    public TextChannelDeletedEvent(TextChannelId id)
    {
        this.TextChannelId = id;
    } 
}