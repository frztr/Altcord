using Domain.Aggregates.User;

namespace Domain.Repositories;

/// <summary>
/// Репозиторий для управления <see cref="User"/>
/// </summary>
public interface IUserRepository : IRepository<UserId, User>
{
}
