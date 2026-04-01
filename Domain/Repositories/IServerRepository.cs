using Domain.Aggregates.Server;

namespace Domain.Repositories;

/// <summary>
/// Репозиторий для <see cref="Server"/>
/// </summary>
public interface IServerRepository : IRepository<ServerId, Server>
{
}
