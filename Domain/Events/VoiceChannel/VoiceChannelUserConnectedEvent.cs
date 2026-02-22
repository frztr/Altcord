using Domain.Aggregates.Client;
using Domain.Aggregates.VoiceChannel;

namespace Domain.Events.VoiceChannel;

/// <summary>
/// Событие подключения пользователя к голосовому каналу
/// </summary>
/// <param name="VoiceChannelId">идентификатор голосового канала</param>
/// <param name="ClientId">идентификатор клиента</param>
public record VoiceChannelUserConnectedEvent(
    VoiceChannelId VoiceChannelId,
    ClientId ClientId) : IDomainEvent
{}