using Domain.Aggregates.VoiceChannelAggregate;

namespace Domain.Events;

public class VoiceChannelDeletedEvent(VoiceChannelId voiceChannelId) : IDomainEvent{}