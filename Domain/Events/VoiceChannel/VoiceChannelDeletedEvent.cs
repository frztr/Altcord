using Domain.Aggregates.VoiceChannel;

namespace Domain.Events.VoiceChannel;

/// <summary>
/// Событие удаление голосового канала
/// </summary>
/// <param name="VoiceChannelId">идентификатор голосового канала</param>
public record VoiceChannelDeletedEvent(VoiceChannelId VoiceChannelId) : IDomainEvent
{
}