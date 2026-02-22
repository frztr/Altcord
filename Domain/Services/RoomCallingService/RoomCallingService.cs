using System.Diagnostics;
using Domain.Aggregates.Call;
using Domain.Aggregates.Client;
using Domain.Aggregates.Room;
using Domain.Entities.VoiceChat;
using Domain.Repositories;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Services.RoomCallingService;

/// <summary>
/// Сервис для управления подключениями клиентов к голосовому звонку комнаты
/// </summary>
public class RoomCallingService(
    VoiceChatConnectionService.VoiceChatConnectionService voiceChatConnectionService,
    ICallRepository callRepository)
{
    /// <summary>
    /// Подключение клиента к активному звонку комнаты
    /// </summary>
    /// <param name="room">комната</param>
    /// <param name="client">клиент</param>
    /// <returns>результат подключения к звонку</returns>
    public Result JoinCall(Room room, Client client)
    {
        Result validationResult = new List<Func<Result>>()
        {
            () => new NotNullValueSpecification("комната").validate(room),
            () => new NotNullValueSpecification("клиент").validate(client),
        }.GetResultOrFirstFailure();
        if(validationResult.IsFailure)
            return validationResult;

        Debug.Assert(room != null, nameof(room) + " != null");
        Debug.Assert(client != null, nameof(client) + " != null");

        if(!room.Users.Contains(client.UserId))
            return Result.Failure("Пользователь не может быть подключен к этой группе");

        Call call;
        bool isNewCall = false;
        if (room.ActiveCall == null)
        {
            Result<Call> createCallResult = room.CreateCall();
            if(createCallResult.IsFailure)
                return Result.Failure(createCallResult.Error);
            call = createCallResult.Value;
            isNewCall = true;
        }
        else
        {
            call = callRepository.GetById(room.ActiveCall);
        }

        Result connectionResult = voiceChatConnectionService.Connect(call, client);
        if (isNewCall && connectionResult.IsSuccess)
            call.CallStatus = CallStatus.ACTIVE;
        return connectionResult;
    }

    /// <summary>
    /// Отключение клиента от активного звонка комнаты
    /// </summary>
    /// <param name="room">комната</param>
    /// <param name="client">клиент</param>
    /// <returns>результат отключения от звонка</returns>
    public Result LeaveCall(Room room, Client client)
    {
        Result validationResult = new List<Func<Result>>()
        {
            () => new NotNullValueSpecification("комната").validate(room),
            () => new NotNullValueSpecification("клиент").validate(client),
        }.GetResultOrFirstFailure();
        if(validationResult.IsFailure)
            return validationResult;
        Debug.Assert(room != null, nameof(room) + " != null");
        Debug.Assert(client != null, nameof(client) + " != null");

        if (room.ActiveCall == null)
            return Result.Failure("Невозможно завершить звонок. Нет активного звонка.");
        Call call = callRepository.GetById(room.ActiveCall);
        Result disconnectionResult = voiceChatConnectionService.Disconnect(call, client);
        if (disconnectionResult.IsFailure)
            return disconnectionResult;
        if (((IVoiceChat)call).Clients.Count == 0)
        {
            call.CallStatus = CallStatus.ENDED;
            room.ActiveCall = null;
        }
        return Result.Success();
    }
}
