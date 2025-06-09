using Domain.Aggregates.ClientAggregate;
using Domain.Aggregates.VoiceChannelAggregate;

namespace Domain.Events;

public class VoiceChannelUserDisconnectedEvent : IDomainEvent
{
    public VoiceChannelId VoiceChannelId { get; set; }

    public ClientId ClientId { get; set; }
    public VoiceChannelUserDisconnectedEvent(
        VoiceChannelId voiceChannelId,
        ClientId clientId
    )
    {
        this.ClientId = clientId;
        this.VoiceChannelId = voiceChannelId;
    }
}