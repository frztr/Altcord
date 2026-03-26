using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Room;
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
    public Room? Room { get; }

    /// <summary>
    /// Тип голосового подключения
    /// </summary>
    public VoiceConnectionType Type { get; }

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="voiceChat"><see cref="VoiceChat"/></param>
    /// <param name="room"><see cref="Room"/></param>
    /// <exception cref="InvalidOperationException">Ошибки создания контекста</exception>
    public VoiceConnection(
        IVoiceChat? voiceChat,
        Room? room)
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

            if (voiceChat is VoiceChannel)
            {
                if (room is not null)
                    throw new InvalidOperationException("If VoiceChat is not Call, Room must be null.");
                Type = VoiceConnectionType.CHANNEL;
            }
        }

        VoiceChat = voiceChat;
        Room = room;
    }
}
