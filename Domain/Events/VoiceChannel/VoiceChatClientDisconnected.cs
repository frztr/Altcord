using Domain.Aggregates.ClientAggregate;
using Domain.Aggregates.VoiceChatAggregate;

namespace Domain.Events;

public enum VoiceChatConnectionStateEventType
{
    CONNECTED,
    DISCONNECTED
}
public record VoiceChatConnectionStateEvent : IDomainEvent
{
    public VoiceChatId voiceChatId { get; }

    public ClientId clientId { get; }

    public VoiceChatConnectionStateEventType eventType { get; }
    public VoiceChatConnectionStateEvent(VoiceChatId voiceChatId, ClientId clientId, VoiceChatConnectionStateEventType eventType)
    {
        this.voiceChatId = voiceChatId;
        this.clientId = clientId;
        this.eventType = eventType;
    }
}