using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.VoiceChannel;
using Domain.Services.VoiceChatConnection;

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

    public Server Server { get; }

    /// <summary>
    /// Контекст подключения к голосовому каналу
    /// </summary>
    /// <param name="voiceChannel"><see cref="VoiceChannel"/></param>
    /// <param name="client">Клиент, выполняющий подключение</param>
    /// <param name="oldClient">Клиент, того же пользователя в данный момент подключенный к голосовому каналу</param>
    public VoiceChannelConnectionContext(Server server, VoiceChannel voiceChannel, Client client,
        Client? oldClient = null) : base(
        voiceChannel, client, oldClient)
    {
        VoiceChannel = voiceChannel;
        Server = server;
    }
}
