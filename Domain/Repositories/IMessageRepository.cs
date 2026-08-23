using Domain.Aggregates.Chat;
using Domain.Aggregates.Message;

namespace Domain.Repositories;

/// <summary>
/// Репозиторий для <see cref="Message"/>
/// </summary>
public interface IMessageRepository : IRepository<MessageId, Message>
{
    /// <summary>
    /// Получить сообщения чата по идентификатору
    /// </summary>
    /// <param name="chatId">идентификатор чата</param>
    /// <param name="limit">количество сообщений</param>
    /// <param name="skip">пропустить некоторое количество сообщений</param>
    /// <returns></returns>
    IEnumerable<Message> GetByChatId(IChatId chatId, int limit, int skip = 0);

    /// <summary>
    /// Получить количество сообщений в чате
    /// </summary>
    /// <param name="chatId">идентификатор чата</param>
    /// <returns>количество сообщений в чате</returns>
    int GetMessageCountByChatId(IChatId chatId);
}
