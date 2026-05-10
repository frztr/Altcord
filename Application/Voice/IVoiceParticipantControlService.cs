using Domain.Entities.VoiceChat;
using Domain.Utils;

namespace ApplicationLayer.Voice;

public interface IVoiceParticipantControlService
{
    public Task<Result> RemoveParticipant(
        IVoiceChatId voiceChatId,
        string participantIdentity,
        CancellationToken ct);
}