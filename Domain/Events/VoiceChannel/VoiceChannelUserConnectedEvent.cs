using Domain.Aggregates.ClientAggregate;
using Domain.Aggregates.VoiceChannelAggregate;
using Domain.Aggregates.VoiceChatAggregate;
using Domain.Events;

public class VoiceChannelUserConnectedEvent : IDomainEvent
{
    public VoiceChannelId VoiceChannelId { get; set; }

    public ClientId ClientId { get; set; }

    public VoiceChannelUserConnectedEvent(
        VoiceChannelId voiceChannelId,
        ClientId clientId
    )
    {
        this.ClientId = clientId;
        this.VoiceChannelId = voiceChannelId;
    }
}