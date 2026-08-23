using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Room;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.VoiceChat;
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
        IVoiceConnection? previousConnection = context.PreviousConnection;

        if (previousConnection != null)
        {
            Result prevConnectionDisconnectResult = PerformDisconnect(new VoiceDisconnectionContext(
                previousConnection,
                context.Client
            ));

            if (prevConnectionDisconnectResult.IsFailure)
                return prevConnectionDisconnectResult;
        }

        if (context.PreviousClient != null)
        {
            Result prevClientDisconnectResult = PerformDisconnect(new VoiceDisconnectionContext(
                context.TargetConnection,
                context.PreviousClient
            ));
            if (prevClientDisconnectResult.IsFailure)
                return prevClientDisconnectResult;
        }

        IVoiceConnection targetConnection = context.TargetConnection;

        switch (targetConnection)
        {
            case RoomVoiceConnection roomTargetConnection:
                RoomConnectionContext roomConnectionContext = new RoomConnectionContext(
                    roomTargetConnection.Room,
                    (targetConnection.VoiceChat as Call),
                    context.Client);
                Result leaveCallResult = roomCallingService.JoinCall(roomConnectionContext);

                if (leaveCallResult.IsFailure)
                    return leaveCallResult;

                roomTargetConnection.ActiveCall = roomConnectionContext.ActiveCall;

                break;
            case VoiceChannelVoiceConnection voiceChannelTargetConnection:
                Result voiceChannelConnectionResult = voiceChannelConnectionService.Connect(
                    new VoiceChannelConnectionContext(
                        voiceChannelTargetConnection.Server,
                        voiceChannelTargetConnection.VoiceChannel,
                        context.Client)
                );

                if (voiceChannelConnectionResult.IsFailure)
                    return voiceChannelConnectionResult;
                break;
        }

        if (previousConnection is RoomVoiceConnection previousRoomVoiceConnection &&
            previousRoomVoiceConnection.ActiveCall != null)
        {
            Result callRoomPersistState =
                PersistCallRoomState(previousRoomVoiceConnection.ActiveCall, previousRoomVoiceConnection.Room);
            if (callRoomPersistState.IsFailure)
                return callRoomPersistState;
        }

        return Result.Success();
    }

    private Result PerformDisconnect(VoiceDisconnectionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        IVoiceConnection connection = context.TargetConnection;

        if (connection is RoomVoiceConnection roomVoiceConnection && roomVoiceConnection.ActiveCall != null)
        {
            Result prevCallLeaveResult = roomCallingService.LeaveCall(new RoomDisconnectionContext(
                roomVoiceConnection.Room,
                roomVoiceConnection.ActiveCall,
                context.Client,
                roomVoiceConnection.LastClient));

            if (prevCallLeaveResult.IsFailure)
                return prevCallLeaveResult;
        }

        if (connection is VoiceChannelVoiceConnection voiceChannelVoiceConnection)
        {
            Result prevVoiceChannelDisconnectResult = voiceChannelConnectionService.Disconnect(
                new VoiceChannelDisconnectionContext(
                    voiceChannelVoiceConnection.Server,
                    voiceChannelVoiceConnection.VoiceChannel,
                    context.Client)
            );

            if (prevVoiceChannelDisconnectResult.IsFailure)
                return prevVoiceChannelDisconnectResult;
        }

        return Result.Success();
    }

    /// <summary>
    /// Выполнить отключение голосового подключения
    /// </summary>
    /// <param name="context"><see cref="VoiceDisconnectionContext"/></param>
    /// <returns>результат отключения</returns>
    public Result Disconnect(VoiceDisconnectionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        Result disconnectResult = PerformDisconnect(context);
        if (disconnectResult.IsFailure)
            return disconnectResult;
        if (context.TargetConnection is RoomVoiceConnection roomVoiceConnection &&
            roomVoiceConnection.ActiveCall != null)
        {
            Result callRoomStatePersistResult =
                PersistCallRoomState(roomVoiceConnection.ActiveCall, roomVoiceConnection.Room);
            if (callRoomStatePersistResult.IsFailure)
                return callRoomStatePersistResult;
        }

        return Result.Success();
    }

    /// <summary>
    /// Согласование состояния звонка с состоянием комнаты.
    /// </summary>
    /// <param name="call"><see cref="Call"/></param>
    /// <param name="room">комната, в которой выполняется звонок</param>
    /// <returns>результат согласования</returns>
    private Result PersistCallRoomState(Call call, IRoom room)
    {
        if (((IVoiceChat)call).Clients.Count == 0)
        {
            Result callEndResult = call.End();
            if (callEndResult.IsFailure)
                return callEndResult;
            room.ActiveCallId = null;
        }

        return Result.Success();
    }
}
