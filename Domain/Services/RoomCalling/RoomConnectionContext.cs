using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.Room;

namespace Domain.Services.RoomCalling;

/// <summary>
/// Контекст подключения к комнате
/// </summary>
public class RoomConnectionContext
{
    /// <summary>
    /// Комната, к которой будет выполняться подключение
    /// </summary>
    public IRoom Room { get; }

    /// <summary>
    /// Активный звонок комнаты.
    /// </summary>
    public Call? ActiveCall { get; set; }

    /// <summary>
    /// Клиент, который будет выполнять подключение
    /// </summary>
    public Client Client { get; }


    /// <summary>
    /// Комната
    /// </summary>
    /// <param name="room"><see cref="Room"/></param>
    /// <param name="activeCall"><see cref="ActiveCall"/></param>
    /// <param name="client"><see cref="Client"/></param>
    /// <exception cref="InvalidOperationException">Ошибки создания контекста</exception>
    public RoomConnectionContext(IRoom room, Call? activeCall, Client client)
    {
        ArgumentNullException.ThrowIfNull(room, nameof(room));
        ArgumentNullException.ThrowIfNull(client, nameof(client));

        if (activeCall != null && !Equals(room.ActiveCallId, activeCall.Id))
            throw new InvalidOperationException("Room.ActiveCallId.Id not equal to activeCall.Id");

        Room = room;
        ActiveCall = activeCall;
        Client = client;
    }
}
