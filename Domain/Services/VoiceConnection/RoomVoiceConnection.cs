using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.Room;
using Domain.Entities.VoiceChat;

namespace Domain.Services.VoiceConnection;

/// <summary>
/// Голосовое подключение к комнате <see cref="IRoom"/>
/// </summary>
public class RoomVoiceConnection : IVoiceConnection
{
    /// <summary>
    /// Комната, к звонку которой выполняется/выполнено подключение. Должна быть не null, если VoiceChat является звонком(Call).
    /// </summary>
    public IRoom Room { get; }

    /// <summary>
    /// Последний клиент голосового подключения. Не может быть null когда список клиентов голосового чата всего 2.
    /// </summary>
    public Client? LastClient { get; }

    /// <summary>
    /// Активный звонок комнаты
    /// </summary>
    public Call? ActiveCall { get; set; }

    /// <summary>
    /// Голосовой чат. Ссылается на активный звонок в комнате.
    /// </summary>
    public IVoiceChat? VoiceChat => ActiveCall;

    /// <summary>
    /// Конструктор объекта подключения к комнате
    /// </summary>
    /// <param name="room"><see cref="Room"/></param>
    /// <param name="call"><see cref="ActiveCall"/></param>
    /// <param name="lastClient"><see cref="LastClient"/></param>
    /// <exception cref="InvalidOperationException">ошибка при создании подключения</exception>
    public RoomVoiceConnection(IRoom room, Call? call, Client? lastClient)
    {
        ArgumentNullException.ThrowIfNull(room);
        Room = room;
        if (call != null)
        {
            if (!Equals(call.RoomId, room.Id))
                throw new InvalidOperationException("Идентификатор комнаты звонка должен совпадать с идентификатором комнаты.");
            if (((IVoiceChat)call).Clients.Count == 2)
            {
                if (lastClient == null)
                    throw new InvalidOperationException("Последний активный клиент не может быть null, когда в количество клиентов голосового чата равно двум.");
                if (!Equals(lastClient.VoiceChatId, call.Id))
                    throw new InvalidOperationException("Голосовой чат последнего активного клиента должен совпадать с идентификатором звонка.");
            }
        }

        LastClient = lastClient;
        ActiveCall = call;
    }
}
