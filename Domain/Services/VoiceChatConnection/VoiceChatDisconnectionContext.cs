using Domain.Aggregates.Client;
using Domain.Entities.VoiceChat;

namespace Domain.Services.VoiceChatConnection;

/// <summary>
/// Контекст отключения от голосового чата
/// </summary>
public class VoiceChatDisconnectionContext
{
    /// <summary>
    /// Голосовой чат, от которого будет выполняться отключение
    /// </summary>
    public IVoiceChat VoiceChat { get; }

    /// <summary>
    /// Клиент, выполняющий отключение от голосового чата
    /// </summary>
    public Client Client { get; }

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="voiceChat"><see cref="VoiceChat"/></param>
    /// <param name="client"><see cref="Client"/></param>
    public VoiceChatDisconnectionContext(IVoiceChat voiceChat, Client client)
    {
        ArgumentNullException.ThrowIfNull(voiceChat, nameof(voiceChat));
        ArgumentNullException.ThrowIfNull(client, nameof(client));

        VoiceChat = voiceChat;
        Client = client;
    }
}
