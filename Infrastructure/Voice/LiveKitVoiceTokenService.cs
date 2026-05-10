using ApplicationLayer.Voice;
using Domain.Entities.VoiceChat;
using Livekit.Server.Sdk.Dotnet;
using Microsoft.Extensions.Options;

namespace Infrastructure.Voice;

public sealed class LiveKitVoiceTokenService(IOptions<LiveKitOptions> options) : IVoiceTokenService
{
    private LiveKitOptions LiveKit => options.Value;

    public string CreateJoinToken(string participantIdentity, string displayName, IVoiceChatId voiceChatId,
        TimeSpan? ttl = null)
    {
        var token = new AccessToken(LiveKit.ApiKey, LiveKit.ApiSecret)
            .WithIdentity(participantIdentity)
            .WithName(displayName)
            .WithGrants(new VideoGrants
            {
                RoomJoin = true,
                Room = $"altcord-r-{voiceChatId.Value:N}",
                CanPublish = true,
                CanSubscribe = true,
                CanPublishData = true
            })
            .WithTtl(ttl ?? TimeSpan.FromMinutes(15));
        return token.ToJwt();
    }
}