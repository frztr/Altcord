using Domain.Aggregates.Client;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.VoiceChat;
using Domain.Services.VoiceChatConnectionService;

namespace Domain.Services.VoiceChannelConnection;

/// <summary>
/// Контекст для подключения к голосовому каналу
/// </summary>
public class VoiceChannelConnectionContext : VoiceChatConnectionContext
{
    /// <summary>
    /// Голосовой канал, к которому будет выполнено подключение
    /// </summary>
    public VoiceChannel VoiceChannel { get; }

    /// <summary>
    /// Контекст подключения к голосовому каналу
    /// </summary>
    /// <param name="voiceChannel"><see cref="VoiceChannel"/></param>
    /// <param name="client">Клиент, выполняющий подключение</param>
    /// <param name="oldClient">Клиент, того же пользователя в данный момент подключенный к голосовому каналу</param>
    public VoiceChannelConnectionContext(VoiceChannel voiceChannel, Client client, Client? oldClient = null) : base(
        voiceChannel, client, oldClient)
    {
        VoiceChannel = voiceChannel;
    }
}
