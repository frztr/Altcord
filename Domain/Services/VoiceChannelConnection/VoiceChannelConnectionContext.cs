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

    /// <summary>
    /// Сервер голосового канала, к которому выполняется подключение
    /// </summary>
    public Server Server { get; }

    /// <summary>
    /// Контекст подключения к голосовому каналу
    /// </summary>
    /// <param name="server"><see cref="Server"/></param>
    /// <param name="voiceChannel"><see cref="VoiceChannel"/></param>
    /// <param name="client">Клиент, выполняющий подключение</param>
    public VoiceChannelConnectionContext(Server server, VoiceChannel voiceChannel, Client client) : base(
        voiceChannel, client)
    {
        VoiceChannel = voiceChannel;
        Server = server;
    }
}
