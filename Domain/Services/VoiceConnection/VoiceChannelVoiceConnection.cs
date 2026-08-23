using Domain.Aggregates.Server;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.VoiceChat;

namespace Domain.Services.VoiceConnection;

/// <summary>
/// Голосовое подключение к голосовому каналу
/// </summary>
public class VoiceChannelVoiceConnection : IVoiceConnection
{
    /// <summary>
    /// Сервер, к которому принадлежит голосовой канал
    /// </summary>
    public Server Server { get; }

    /// <summary>
    /// Голосовой канал, к которому выполняется/выполнено подключение.
    /// </summary>
    public VoiceChannel VoiceChannel { get; }

    /// <inheritdoc />
    public IVoiceChat VoiceChat => VoiceChannel;

    /// <summary>
    /// Конструктор подключения
    /// </summary>
    /// <param name="server"><see cref="Server"/></param>
    /// <param name="voiceChannel"><see cref="VoiceChannel"/></param>
    /// <exception cref="InvalidOperationException">ошибки валидации</exception>
    public VoiceChannelVoiceConnection(Server server, VoiceChannel voiceChannel)
    {
        ArgumentNullException.ThrowIfNull(server);
        ArgumentNullException.ThrowIfNull(voiceChannel);
        if (!Equals(voiceChannel.ServerId, server.Id))
            throw new InvalidOperationException("Идентификатор сервера должен совпадать с идентификатором сервера голосового канала.");
        Server = server;
        VoiceChannel = voiceChannel;
    }
}
