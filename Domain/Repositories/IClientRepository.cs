using Domain.Aggregates.Client;
using Domain.Entities.VoiceChat;

namespace Domain.Repositories;

/// <summary>
/// Репозиторий для <see cref="Client"/>
/// </summary>
public interface IClientRepository : IRepository<ClientId, Client>
{
    /// <summary>
    /// Клиенты, у которых текущий голосовой чат — один из указанных голосовых чатов.
    /// </summary>
    IReadOnlyList<Client> FindConnectedToVoiceChats(IReadOnlyCollection<IVoiceChatId> voiceChatIds);
}
