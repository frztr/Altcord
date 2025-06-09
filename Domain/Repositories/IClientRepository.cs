using Domain.Aggregates.ClientAggregate;

namespace Domain.Repositories;

public interface IClientRepository
{
    public Client getById(ClientId id);

    public void Save(Client client);
}