using Domain.Aggregates.ServerAggregate;

namespace Domain.Repositories;

public interface IServerRepository
{
    public ServerId getNextId();
    public Server getById(ServerId serverId);
    public IEnumerable<Server> getByIds(IEnumerable<ServerId> serverIds);

    public void Add(Server server);
}