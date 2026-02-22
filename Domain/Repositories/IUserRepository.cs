using Domain.Aggregates.User;

namespace Domain.Repositories;

/// <summary>
/// Репозиторий для <see cref="IUserRepository"/>
/// </summary>
public interface IUserRepository : IRepository<UserId, User>
{
}