using System.Collections.ObjectModel;
using Domain.Aggregates.Client;
using Domain.Aggregates.Room;
using Domain.Entities;
using Domain.Entities.VoiceChat;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Aggregates.CallAggregate;

/// <summary>
/// Идентификатор класса <see cref="Call"/>
/// </summary>
public class CallId : GuidIdentity, IVoiceChatId
{
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id">Идентификатор</param>
    public CallId(Guid id) : base(id)
    {
    }
}

/// <summary>
/// Голосовой звонок
/// </summary>
public class Call : IVoiceChat
{
    /// <summary>
    /// <see cref="VoiceChat"/>
    /// </summary>
    private readonly VoiceChat voiceChat;

    /// <summary>
    /// Идентификатор
    /// </summary>
    public CallId Id { get; }

    /// <summary>
    /// <see cref="CallStatus"/>
    /// </summary>
    public CallStatus CallStatus { get; private set; }

    /// <summary>
    /// Идентификатор комнаты
    /// </summary>
    public RoomId RoomId { get; }

    /// <summary>
    /// Дата и время начала звонка
    /// </summary>
    public DateTime? DateTimeBegan { get; private set; }

    /// <summary>
    /// Дата и время окончания звонка
    /// </summary>
    public DateTime? DateTimeEnd { get; private set; }

    IVoiceChatId IVoiceChat.Id => Id;
    ReadOnlyCollection<VoiceChatClient> IVoiceChat.Clients => voiceChat.Clients.AsReadOnly();

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id"><see cref="Id">Идентификатор</see></param>
    /// <param name="callStatus"><see cref="CallStatus">Статус звонка</see></param>
    /// <param name="roomId"><see cref="RoomId">Идентификатор комнаты</see></param>
    /// <param name="voiceChat"><see cref="VoiceChat">Голосовой чат</see></param>
    /// <param name="dateTimeBegan"><see cref="DateTimeBegan">Дата и время начала звонка</see></param>
    /// <param name="dateTimeEnd"><see cref="DateTimeEnd">Дата и время окончания звонка</see></param>
    private Call(
        CallId id,
        CallStatus callStatus,
        RoomId roomId,
        VoiceChat voiceChat,
        DateTime? dateTimeBegan = null,
        DateTime? dateTimeEnd = null
    )
    {
        Id = id;
        CallStatus = callStatus;
        this.voiceChat = voiceChat;
        RoomId = roomId;
        DateTimeBegan = dateTimeBegan;
        DateTimeEnd = dateTimeEnd;
    }

    /// <summary>
    /// Подключение клиента к каналу
    /// </summary>
    /// <param name="client"><see cref="Client">Клиент</see></param>
    /// <returns><see cref="Result">Результат подключения</see></returns>
    public Result Connect(Client.Client client)
    {
        if (CallStatus == CallStatus.ENDED)
            return Result.Failure("Звонок завершён.");
        return voiceChat.Connect(client);
    }

    /// <summary>
    /// Отключение клиента от канала
    /// </summary>
    /// <param name="client"><see cref="Client">Клиент</see></param>
    /// <returns><see cref="Result">Результат отключения от канала</see></returns>
    public Result Disconnect(Client.Client client)
    {
        if (CallStatus == CallStatus.ENDED)
            return Result.Failure("Звонок завершён.");
        Result disconnectionResult = voiceChat.Disconnect(client);
        if (disconnectionResult.IsFailure)
            return disconnectionResult;
        if (voiceChat.Clients.Count == 0)
        {
            DateTimeEnd = DateTime.UtcNow;
            CallStatus = CallStatus.ENDED;
        }

        return Result.Success();
    }

    /// <summary>
    /// Начать звонок
    /// </summary>
    /// <returns><see cref="Result">Результат операции</see></returns>
    public Result Begin()
    {
        if (CallStatus != CallStatus.IDLE)
            return Result.Failure("Нельзя начать звонок повторно.");
        DateTimeBegan = DateTime.UtcNow;
        CallStatus = CallStatus.ACTIVE;
        return Result.Success();
    }

    /// <summary>
    /// Завершить звонок
    /// </summary>
    /// <returns>результат операции</returns>
    public Result End()
    {
        if (CallStatus != CallStatus.ACTIVE)
            return Result.Failure("Нельзя завершить неактивный звонок.");
        DateTimeEnd = DateTime.UtcNow;
        CallStatus = CallStatus.ENDED;
        return Result.Success();
    }

    /// <summary>
    /// Фабрика для создания <see cref="Call"/>
    /// </summary>
    /// <param name="id"><see cref="Id">Идентификатор</see></param>
    /// <param name="callStatus"><see cref="CallStatus">Статус звонка</see></param>
    /// <param name="roomId"><see cref="RoomId">Идентификатор комнаты</see></param>
    /// <param name="dateTimeBegan"><see cref="DateTimeBegan">Дата и время начала звонка</see></param>
    /// <param name="dateTimeEnd"><see cref="DateTimeEnd">Дата и время окончания звонка</see></param>
    /// <returns>звонок</returns>
    public static Result<Call> Create(
        CallId id,
        CallStatus callStatus,
        RoomId roomId,
        DateTime? dateTimeBegan = null,
        DateTime? dateTimeEnd = null,
        List<Client.Client>? activeClients = null)
    {
        Result validationResult = new List<Func<Result>>
        {
            () => new NotNullSpecification("идентификатор звонка").Validate(id),
            () => new NotNullSpecification("идентификатор комнаты").Validate(roomId)
        }.GetResultOrFirstFailure();
        if (validationResult.IsFailure)
            return Result<Call>.Failure(validationResult.Error);
        Result<VoiceChat> voiceChatCreateResult = VoiceChat.Create(id, activeClients);
        if (voiceChatCreateResult.IsFailure)
            return Result<Call>.Failure(voiceChatCreateResult.Error);
        Call call = new Call(id, callStatus, roomId, voiceChatCreateResult.Value, dateTimeBegan, dateTimeEnd);
        return Result<Call>.Success(call);
    }
}
