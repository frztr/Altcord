using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.VoiceChat;
using Domain.Repositories;

namespace Infrastructure.Persistence.Repositories;

public sealed class VoiceChatRepository(ICallRepository callRepository, IVoiceChannelRepository voiceChannelRepository)
    : IVoiceChatRepository
{
    public IVoiceChat? FindByGuid(Guid guid)
    {
        Call? call = callRepository.FindById(new CallId(guid));
        if (call is not null)
            return call;
        VoiceChannel? channel = voiceChannelRepository.FindById(new VoiceChannelId(guid));
        return channel;
    }

    public IVoiceChat? FindById(IVoiceChatId voiceChatId) => voiceChatId switch
    {
        CallId callId => callRepository.FindById(callId),
        VoiceChannelId voiceChannelId => voiceChannelRepository.FindById(voiceChannelId),
        _ => null
    };
}