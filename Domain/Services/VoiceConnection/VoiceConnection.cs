
using Domain.Aggregates.Server;
using Domain.Entities.VoiceChat;

namespace Domain.Services.VoiceConnection;

/// <summary>
/// Голосовое подключение
/// </summary>
public interface IVoiceConnection
{
    /// <summary>
    /// Целевой голосовой чат подключения
    /// </summary>
    public IVoiceChat? VoiceChat { get; }
}
