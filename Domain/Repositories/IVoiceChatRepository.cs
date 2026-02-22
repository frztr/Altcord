using Domain.Entities.VoiceChat;

namespace Domain.Repositories;

/// <summary>
/// Репозиторий для <see cref="IVoiceChat"/>
/// </summary>
public interface IVoiceChatRepository : IRepository<IVoiceChatId, IVoiceChat>
{
}