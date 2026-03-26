using Domain.Aggregates.Client;
using Domain.Entities.VoiceChat;

namespace Domain.Events.VoiceChannel;

/// <summary>
/// Состояния подключения к голосовому чату
/// </summary>
public enum VoiceChatConnectionState
{
    CONNECTED,
    DISCONNECTED
}

/// <summary>
/// Событие изменения подключения к голосовому чату
/// </summary>
/// <param name="VoiceChatId">идентификатор голосового чата</param>
/// <param name="ClientId">идентификатор клиента</param>
/// <param name="ConnectionState">состояния подключения</param>
public record VoiceChatConnectionStateEvent(
    IVoiceChatId VoiceChatId,
    ClientId ClientId,
    VoiceChatConnectionState ConnectionState)
    : IDomainEvent;
