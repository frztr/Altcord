using Domain.Aggregates.Chat;

namespace Domain.Repositories;

/// <summary>
/// Репозиторий для <see cref="IChat"/>
/// </summary>
public interface IChatRepository : IRepository<IChatId, IChat>
{
}
