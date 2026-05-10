using Domain.Aggregates.Client;
using Domain.Entities.VoiceChat;

namespace Domain.Services.VoiceChatConnection;

/// <summary>
/// Контекст подключения к голосовому чату
/// </summary>
public class VoiceChatConnectionContext
{
    /// <summary>
    /// Голосовой чат, к которому будет выполняться подключение
    /// </summary>
    public IVoiceChat VoiceChat { get; }

    /// <summary>
    /// Клиент выполняющий подключение
    /// </summary>
    public Client Client { get; }

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="voiceChat"><see cref="VoiceChat"/></param>
    /// <param name="client"><see cref="Client"/></param>
    /// <param name="oldClient"><see cref="OldClient"/></param>
    /// <exception cref="InvalidOperationException">Ошибки создания контекста</exception>
    public VoiceChatConnectionContext(IVoiceChat voiceChat, Client client)
    {
        ArgumentNullException.ThrowIfNull(voiceChat, nameof(voiceChat));
        ArgumentNullException.ThrowIfNull(client, nameof(client));

        VoiceChat = voiceChat;
        Client = client;
    }
}
