using Domain.Aggregates.Client;
using Domain.Aggregates.VoiceChannel;

namespace Domain.Events.VoiceChannel;

/// <summary>
/// Событие отключения от голосового канала
/// </summary>
/// <param name="VoiceChannelId">идентификатор голосового канала</param>
/// <param name="ClientId">идентификатор клиента</param>
public record VoiceChannelUserDisconnectedEvent(
    VoiceChannelId VoiceChannelId,
    ClientId ClientId) : IDomainEvent
{
}
