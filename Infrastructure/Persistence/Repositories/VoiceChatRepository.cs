using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.VoiceChat;
using Domain.Repositories;

namespace Infrastructure.Persistence.Repositories;

public sealed class VoiceChatRepository(ICallRepository callRepository, IVoiceChannelRepository voiceChannelRepository)
    : IVoiceChatRepository
{
    public IVoiceChat? FindByGuid(Guid voiceChatId)
    {
        Call? call = callRepository.FindById(new CallId(voiceChatId));
        if (call is not null)
            return call;
        VoiceChannel? channel = voiceChannelRepository.FindById(new VoiceChannelId(voiceChatId));
        return channel;
    }

    public IVoiceChat? FindById(IVoiceChatId voiceChatId) => voiceChatId switch
    {
        CallId callId => callRepository.FindById(callId),
        VoiceChannelId voiceChannelId => voiceChannelRepository.FindById(voiceChannelId),
        _ => null
    };
}