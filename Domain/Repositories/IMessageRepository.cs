using Domain.Aggregates.Message;

namespace Domain.Repositories;

/// <summary>
/// Репозиторий для <see cref="Message"/>
/// </summary>
public interface IMessageRepository : IRepository<MessageId, Message>
{
}