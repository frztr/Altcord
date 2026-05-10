using Domain.Entities.VoiceChat;

namespace Domain.Repositories;

public interface IVoiceChatRepository
{
    IVoiceChat? FindByGuid(Guid voiceChatId);

    IVoiceChat? FindById(IVoiceChatId voiceChatId);
}
