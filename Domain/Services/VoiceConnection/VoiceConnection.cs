using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Room;
using Domain.Aggregates.Server;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.VoiceChat;

namespace Domain.Services.VoiceConnection;

/// <summary>
/// Голосовое подключение
/// </summary>
public class VoiceConnection
{
    /// <summary>
    /// Целевой голосовой чат подключения
    /// </summary>
    public IVoiceChat? VoiceChat { get; set; }

    /// <summary>
    /// Комната, к звонку которой выполняется подключение. Должна быть не null, если VoiceChat является звонком(Call).
    /// </summary>
    public IRoom? Room { get; }

    /// <summary>
    /// Тип голосового подключения
    /// </summary>
    public VoiceConnectionType Type { get; }

    /// <summary>
    /// Сервер. Свойство должно быть заполнено, когда подключение представляет собой подключение к каналу.
    /// </summary>
    public Server? Server { get; }

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="voiceChat"><see cref="VoiceChat"/></param>
    /// <param name="room"><see cref="Room"/></param>
    /// <param name="server"><see cref="Server"/></param>
    /// <exception cref="InvalidOperationException">Ошибки создания контекста</exception>
    public VoiceConnection(
        IVoiceChat? voiceChat,
        IRoom? room,
        Server? server)
    {
        Type = VoiceConnectionType.CALL;

        if (voiceChat != null)
        {
            if (voiceChat is Call call)
            {
                if (room is null)
                    throw new InvalidOperationException("If VoiceChat is Call, Room cannot be null.");
                if (!Equals(call.RoomId, room.Id))
                    throw new InvalidOperationException("Call.Room must be equal to Room.");
                Type = VoiceConnectionType.CALL;
            }
            else
            {
                if (room is not null)
                    throw new InvalidOperationException("If VoiceChat is not Call, Room must be null.");
            }

            if (voiceChat is VoiceChannel)
            {
                if (server is null)
                    throw new InvalidOperationException("If VoiceChat is VoiceChannel, Server cannot be null.");
                Type = VoiceConnectionType.CHANNEL;
            }
            else
            {
                if (server is not null)
                    throw new InvalidOperationException("If VoiceChat is not VoiceChannel, Server must be null.");
            }
        }

        VoiceChat = voiceChat;
        Room = room;
        Server = server;
    }
}
