using ApplicationLayer.Voice;
using Domain.Entities.VoiceChat;
using Domain.Utils;
using Livekit.Server.Sdk.Dotnet;
using Microsoft.Extensions.Options;

namespace Infrastructure.Voice;

public sealed class LiveKitVoiceParticipantControlService(IOptions<LiveKitOptions> options)
    : IVoiceParticipantControlService
{
    private LiveKitOptions LiveKit => options.Value;

    public async Task<Result> RemoveParticipant(
        IVoiceChatId voiceChatId,
        string participantIdentity,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(participantIdentity))
            return Result.Failure("participantIdentity is required.");
        string roomName = $"altcord-r-{voiceChatId.Value:N}";
        try
        {
            var roomService = new RoomServiceClient(LiveKit.PublicUrl, LiveKit.ApiKey, LiveKit.ApiSecret);
            await roomService.RemoveParticipant(new RoomParticipantIdentity
            {
                Room = roomName,
                Identity = participantIdentity
            });
            return Result.Success();
        }
        catch (Exception ex) when (IsParticipantAlreadyAbsent(ex))
        {
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure($"LiveKit remove participant failed: {ex.Message}");
        }
    }
    
    private static bool IsParticipantAlreadyAbsent(Exception ex)
    {
        string msg = ex.Message.ToLowerInvariant();
        return msg.Contains("participant does not exist")
               || msg.Contains("participant not found")
               || msg.Contains("not found");
    }
}