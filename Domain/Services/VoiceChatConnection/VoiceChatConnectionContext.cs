using System.Diagnostics;
using Domain.Aggregates.Client;
using Domain.Entities.VoiceChat;

namespace Domain.Services.VoiceChatConnectionService;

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
    /// Другой клиент, который подключен к данному головому чату
    /// </summary>
    public Client? OldClient { get; }

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="voiceChat"><see cref="VoiceChat"/></param>
    /// <param name="client"><see cref="Client"/></param>
    /// <param name="oldClient"><see cref="OldClient"/></param>
    /// <exception cref="InvalidOperationException">Ошибки создания контекста</exception>
    public VoiceChatConnectionContext(IVoiceChat voiceChat, Client client,
        Client? oldClient = null)
    {
        ArgumentNullException.ThrowIfNull(voiceChat, nameof(voiceChat));
        ArgumentNullException.ThrowIfNull(client, nameof(client));

        if (oldClient != null && !Equals(oldClient.UserId, client.UserId))
            throw new InvalidOperationException(
                "OldClient.UserId not equal to Client.UserId");


        if (oldClient != null && (oldClient.VoiceChatId != voiceChat.Id))
            throw new InvalidOperationException(
                "OldClient.VoiceChatId not equal VoiceChat.Id");

        VoiceChat = voiceChat;
        Client = client;
        OldClient = oldClient;
    }
}
