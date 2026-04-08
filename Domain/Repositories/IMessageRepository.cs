using Domain.Aggregates.Chat;
using Domain.Aggregates.Message;

namespace Domain.Repositories;

/// <summary>
/// Репозиторий для <see cref="Message"/>
/// </summary>
public interface IMessageRepository : IRepository<MessageId, Message>
{
    IEnumerable<Message> GetByChatId(IChatId chatId, int limit, int skip = 0);

    int CountByChatId(IChatId chatId);
}
