using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.VoiceChannel;
using Domain.Services.RoomCalling;
using Domain.Services.VoiceChannelConnection;
using Domain.Utils;

namespace Domain.Services.VoiceConnection;

/// <summary>
/// Сервис для управления голосовыми подключениями
/// </summary>
/// <param name="roomCallingService"><see cref="RoomCallingService"/></param>
/// <param name="voiceChannelConnectionService"><see cref="VoiceChannelConnectionService"/></param>
public class VoiceConnectionService(
    RoomCallingService roomCallingService,
    VoiceChannelConnectionService voiceChannelConnectionService)
{
    /// <summary>
    /// Выполнение подключения
    /// </summary>
    /// <param name="context"><see cref="VoiceConnectionContext"/></param>
    /// <returns>результат подключения</returns>
    /// <exception cref="InvalidOperationException">Ошибки контракта данных</exception>
    public Result Connect(VoiceConnectionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        VoiceConnection? previousConnection = context.PreviousConnection;
        if (previousConnection != null)
        {
            if (previousConnection.VoiceChat is Call previousCall)
            {
                Result prevCallLeaveResult = roomCallingService.LeaveCall(new RoomDisconnectionContext(
                    previousConnection.Room ?? throw new InvalidOperationException("Room of previous Call is null"),
                    previousCall,
                    context.Client,
                    context.PreviousClient));

                if (prevCallLeaveResult.IsFailure)
                    return prevCallLeaveResult;
            }

            if (previousConnection.Type is VoiceConnectionType.CHANNEL)
            {
                Result prevVoiceChannelDisconnectResult = voiceChannelConnectionService.Disconnect(
                    new VoiceChannelDisconnectionContext(
                        previousConnection.Server!,
                        (previousConnection.VoiceChat as VoiceChannel)!,
                        context.Client)
                );

                if (prevVoiceChannelDisconnectResult.IsFailure)
                    return prevVoiceChannelDisconnectResult;
            }
        }

        VoiceConnection targetConnection = context.TargetConnection;

        switch (targetConnection.Type)
        {
            case VoiceConnectionType.CALL:
                RoomConnectionContext roomConnectionContext = new RoomConnectionContext(
                    targetConnection.Room ?? throw new InvalidOperationException("Room of target Call is null"),
                    (targetConnection.VoiceChat as Call),
                    context.Client,
                    context.PreviousClient);
                Result leaveCallResult = roomCallingService.JoinCall(roomConnectionContext);

                if (leaveCallResult.IsFailure)
                    return leaveCallResult;

                targetConnection.VoiceChat = roomConnectionContext.ActiveCall;

                break;
            case VoiceConnectionType.CHANNEL:
                Result voiceChannelConnectionResult = voiceChannelConnectionService.Connect(
                    new VoiceChannelConnectionContext(
                        targetConnection.Server!,
                        targetConnection.VoiceChat as VoiceChannel ??
                        throw new InvalidOperationException(
                            "Channel of target Voice Channel is null"),
                        context.Client)
                );

                if (voiceChannelConnectionResult.IsFailure)
                    return voiceChannelConnectionResult;
                break;
        }

        return Result.Success();
    }
}
