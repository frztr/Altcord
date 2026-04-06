using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.VoiceChannel;
using Domain.Services.VoiceChatConnection;

namespace Domain.Services.VoiceChannelConnection;

/// <summary>
/// Контекст отключения от голосового канала
/// </summary>
public class VoiceChannelDisconnectionContext : VoiceChatDisconnectionContext
{
    /// <summary>
    /// Канал, от которого выполняется отключение
    /// </summary>
    public VoiceChannel VoiceChannel { get; }

    /// <summary>
    /// Сервер канала, от которого выполняется отключение
    /// </summary>
    public Server Server { get; }

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="voiceChannel"><see cref="VoiceChannel"/></param>
    /// <param name="client">Клиент, отключаемый от канала</param>
    /// <param name="server">Сервер голосового канала</param>
    public VoiceChannelDisconnectionContext(Server server, VoiceChannel voiceChannel, Client client) : base(
        voiceChannel, client)
    {
        ArgumentNullException.ThrowIfNull(voiceChannel, nameof(voiceChannel));
        ArgumentNullException.ThrowIfNull(server, nameof(server));
        VoiceChannel = voiceChannel;
        Server = server;
    }
}
