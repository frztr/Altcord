using System.Diagnostics;
using Domain.Aggregates.CallAggregate;
using Domain.Entities.VoiceChat;
using Domain.Services.VoiceChatConnection;
using Domain.Services.VoiceChatConnectionService;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Services.RoomCalling;

/// <summary>
/// Сервис для управления подключениями клиентов к голосовому звонку комнаты
/// </summary>
public class RoomCallingService(
    VoiceChatConnectionService.VoiceChatConnectionService voiceChatConnectionService)
{
    /// <summary>
    /// Подключение клиента к активному звонку комнаты
    /// </summary>
    /// <param name="roomConnectionContext">контекст подключения к активному звонку комнаты</param>
    /// <returns>результат подключения к звонку</returns>
    public Result JoinCall(RoomConnectionContext roomConnectionContext)
    {
        Debug.Assert(roomConnectionContext != null, "roomConnectionContext != null");
        Result validationResult = new List<Func<Result>>()
        {
            () => new NotNullSpecification("комната").Validate(roomConnectionContext.Room),
            () => new NotNullSpecification("клиент").Validate(roomConnectionContext.Client),
        }.GetResultOrFirstFailure();
        if (validationResult.IsFailure)
            return validationResult;

        if (!roomConnectionContext.Room.Users.Contains(roomConnectionContext.Client.UserId))
            return Result.Failure("Пользователь не может быть подключен к этому звонку");


        if (roomConnectionContext.ActiveCall == null)
        {
            Result<Call> beginNewCallResult = roomConnectionContext.Room.BeginNewCall();
            if (beginNewCallResult.IsFailure)
                return Result.Failure(beginNewCallResult.Error);
            roomConnectionContext.ActiveCall = beginNewCallResult.Value;
        }

        return voiceChatConnectionService.Connect(new VoiceChatConnectionContext(roomConnectionContext.ActiveCall,
            roomConnectionContext.Client, roomConnectionContext.OldClient));
    }

    /// <summary>
    /// Отключение клиента от активного звонка комнаты
    /// </summary>
    /// <param name="roomDisconnectionContext">контекст отключения от активного звонка комнаты</param>
    /// <returns>результат отключения от звонка</returns>
    public Result LeaveCall(RoomDisconnectionContext roomDisconnectionContext)
    {
        Debug.Assert(roomDisconnectionContext != null, "roomDisconnectionContext != null");
        Result validationResult = new List<Func<Result>>()
        {
            () => new NotNullSpecification("комната").Validate(roomDisconnectionContext.Room),
            () => new NotNullSpecification("клиент").Validate(roomDisconnectionContext.Client),
        }.GetResultOrFirstFailure();
        if (validationResult.IsFailure)
            return validationResult;

        Result disconnectionResult = voiceChatConnectionService.Disconnect(
            new VoiceChatDisconnectionContext(roomDisconnectionContext.ActiveCall, roomDisconnectionContext.Client));
        if (disconnectionResult.IsFailure)
            return disconnectionResult;
        if (((IVoiceChat)roomDisconnectionContext.ActiveCall).Clients.Count == 0)
        {
            Result callEndingResult = roomDisconnectionContext.ActiveCall.End();
            if (callEndingResult.IsFailure)
                return callEndingResult;
            roomDisconnectionContext.Room.ActiveCallId = null;
        }

        IReadOnlyCollection<VoiceChatClient> leftedClients = ((IVoiceChat)roomDisconnectionContext.ActiveCall).Clients;

        if (leftedClients.Count < 2 && roomDisconnectionContext.LastClient != null)
        {
            LeaveCall(new RoomDisconnectionContext(roomDisconnectionContext.Room,
                roomDisconnectionContext.ActiveCall, roomDisconnectionContext.LastClient, null));
        }

        return Result.Success();
    }
}
