using Domain.Entities.VoiceChat;

namespace ApplicationLayer.Voice;

public interface IVoiceTokenService
{
    string CreateJoinToken(
        string participantIdentity,
        string displayName,
        IVoiceChatId voiceChatId,
        TimeSpan? ttl = null);
}
