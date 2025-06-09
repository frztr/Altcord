using Domain.Aggregates.MessageAggregate;

namespace Domain.Events;

public class MessageDeletedEvent : IDomainEvent
{
    public MessageId Id { get; }

    public MessageDeletedEvent(MessageId messageId)
    {
        this.Id = messageId;
    }
}