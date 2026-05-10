using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.Room;
using Domain.Entities.VoiceChat;

namespace Domain.Services.VoiceConnection;

public class RoomVoiceConnection : IVoiceConnection
{
    /// <summary>
    /// Комната, к звонку которой выполняется подключение. Должна быть не null, если VoiceChat является звонком(Call).
    /// </summary>
    public IRoom Room { get; }

    public Client? LastClient { get; }

    public Call? ActiveCall { get; set; }

    public IVoiceChat? VoiceChat => ActiveCall;

    public RoomVoiceConnection(IRoom room, Call? call, Client? lastClient)
    {
        ArgumentNullException.ThrowIfNull(room);
        Room = room;
        if (call != null)
        {
            if (!Equals(call.RoomId, room.Id))
                throw new InvalidOperationException("Call.RoomId must be equal to Room.");
            if (((IVoiceChat)call).Clients.Count == 2)
            {
                if (lastClient == null)
                    throw new InvalidOperationException("LastClient cannot be null, when voiceChat.Clients.Count == 2");
                if (!Equals(lastClient.VoiceChatId, call.Id))
                    throw new InvalidOperationException("LastClient.VoiceChatId must be equal to Call.");
            }
        }

        LastClient = lastClient;
        ActiveCall = call;
    }
}
