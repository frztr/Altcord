using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.Room;
using Domain.Entities.VoiceChat;

namespace Domain.Services.RoomCalling;

/// <summary>
/// Контекст подключения к комнате
/// </summary>
public class RoomConnectionContext
{
    /// <summary>
    /// Комната, к которой будет выполняться подключение
    /// </summary>
    public Room Room { get; }

    /// <summary>
    /// Активный звонок комнаты.
    /// </summary>
    public Call? ActiveCall { get; set; }

    /// <summary>
    /// Клиент, который будет выполнять подключение
    /// </summary>
    public Client Client { get; }

    /// <summary>
    /// Клиент этого же пользователя, в данный момент подключенный к комнате.
    /// </summary>
    public Client? OldClient { get; }

    /// <summary>
    /// Комната
    /// </summary>
    /// <param name="room"><see cref="Room"/></param>
    /// <param name="activeCall"><see cref="ActiveCall"/></param>
    /// <param name="client"><see cref="Client"/></param>
    /// <param name="oldClient"><see cref="OldClient"/></param>
    /// <exception cref="InvalidOperationException">Ошибки создания контекста</exception>
    public RoomConnectionContext(Room room, Call? activeCall, Client client,
        Client? oldClient = null)
    {
        ArgumentNullException.ThrowIfNull(room, nameof(room));
        ArgumentNullException.ThrowIfNull(client, nameof(client));

        if (activeCall != null && !Equals(room.ActiveCall, activeCall.Id))
            throw new InvalidOperationException("Room.ActiveCall.Id not equal to activeCall.Id");

        Room = room;
        ActiveCall = activeCall;
        Client = client;
        OldClient = oldClient;
    }
}
