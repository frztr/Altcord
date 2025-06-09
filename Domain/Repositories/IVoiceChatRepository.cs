using Domain.Aggregates.VoiceChatAggregate;

namespace Domain.Repositories;

public interface IVoiceChatRepository
{
    public VoiceChat getById(VoiceChatId id);

    public void Save(VoiceChat voiceChat);

    public VoiceChatId getNextId();

    public void Add(VoiceChat voiceChat);
}