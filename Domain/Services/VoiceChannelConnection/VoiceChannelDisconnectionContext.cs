using Domain.Aggregates.Client;
using Domain.Aggregates.VoiceChannel;
using Domain.Services.VoiceChatConnection;
using Domain.Services.VoiceChatConnectionService;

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
    /// Конструктор
    /// </summary>
    /// <param name="voiceChannel"><see cref="VoiceChannel"/></param>
    /// <param name="client">Клиент, отключаемый от канала</param>
    public VoiceChannelDisconnectionContext(VoiceChannel voiceChannel, Client client) : base(voiceChannel, client)
    {
        ArgumentNullException.ThrowIfNull(voiceChannel, nameof(voiceChannel));
        VoiceChannel = voiceChannel;
    }
}
