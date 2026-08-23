using Domain.Entities.VoiceChat;

namespace Domain.Repositories;

/// <summary>
/// Репозиторий для управления <see cref="IVoiceChat"/>
/// </summary>
public interface IVoiceChatRepository
{
    /// <summary>
    /// Найти голосовой чат по guid-идентификатору
    /// </summary>
    /// <param name="guid">guid-идентификатор голосового чата</param>
    /// <returns><c>голосовой чат/null</c></returns>
    IVoiceChat? FindByGuid(Guid guid);

    /// <summary>
    /// Найти голосовой чат по идентификатору
    /// </summary>
    /// <param name="voiceChatId">идентификатор голосового чата</param>
    /// <returns><c>голосовой чат/null</c></returns>
    IVoiceChat? FindById(IVoiceChatId voiceChatId);
}
