using Domain.Aggregates.Client;

namespace Domain.Repositories;

/// <summary>
/// Репозиторий для <see cref="Client"/>
/// </summary>
public interface IClientRepository : IRepository<ClientId, Client>
{
}