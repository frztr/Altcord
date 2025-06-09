using Domain.Aggregates.VoiceChannelAggregate;

namespace Domain.Repositories;

public interface IVoiceChannelRepository
{
    public VoiceChannelId getNextId();

    public void Add(VoiceChannel voiceChannel);

    public void Delete(VoiceChannel voiceChannel);

    public void Save(VoiceChannel voiceChannel);
}