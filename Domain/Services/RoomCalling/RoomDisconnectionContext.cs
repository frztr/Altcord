using System.Diagnostics;
using System.Runtime.Serialization;
using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.Room;
using Domain.Entities.VoiceChat;

namespace Domain.Services.RoomCalling;

/// <summary>
/// Контекст отключения от комнаты
/// </summary>
public class RoomDisconnectionContext
{
    /// <summary>
    /// Комната, от которой будет выполняться отключение
    /// </summary>
    public Room Room { get; }

    /// <summary>
    /// Активный звонок комнаты
    /// </summary>
    public Call ActiveCall { get; }

    /// <summary>
    /// Клиент, которого необходимо отключить
    /// </summary>
    public Client Client { get; }

    /// <summary>
    /// Последний клиент. Клиент, который останется последним в этой комнате, и должен будет быть отключен также. Подгружается при отключении предпоследнего клиента комнаты.
    /// </summary>
    public Client? LastClient { get; }

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="room"><see cref="Room"/></param>
    /// <param name="activeCall"><see cref="ActiveCall"/></param>
    /// <param name="client"><see cref="Client"/></param>
    /// <param name="lastClient"><see cref="LastClient"/></param>
    /// <exception cref="InvalidDataException">Ошибки создания контекста</exception>
    public RoomDisconnectionContext(Room room, Call activeCall, Client client, Client? lastClient)
    {
        ArgumentNullException.ThrowIfNull(room);
        ArgumentNullException.ThrowIfNull(activeCall);
        ArgumentNullException.ThrowIfNull(client);

        if (!Equals(room.ActiveCall, activeCall.Id))
            throw new InvalidDataException("Room.ActiveCall.Id must be equal to ActiveCall.Id.");

        if (((IVoiceChat)activeCall).Clients.Count == 2 && lastClient == null)
        {
            throw new InvalidDataException(
                "При отключении клиента от голосового звонка с 2 участниками, необходимо предоставить оставшийся клиент.");
        }

        if (lastClient != null &&
            !((IVoiceChat)activeCall).Clients.Select(c => c.ClientId).Contains(lastClient.Id))
            throw new InvalidDataException("Остающийся в звонке клиент не связан с этим звонком");

        Room = room;
        ActiveCall = activeCall;
        Client = client;
        LastClient = lastClient;
    }
}
