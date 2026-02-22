using Domain.Aggregates.VoiceChannel;

namespace Domain.Repositories;

/// <summary>
/// Репозиторий для <see cref="VoiceChannel"/>
/// </summary>
public interface IVoiceChannelRepository : IRepository<VoiceChannelId, VoiceChannel>
{
}