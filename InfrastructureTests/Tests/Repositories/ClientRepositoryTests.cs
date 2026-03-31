using Domain.Aggregates.Client;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Infrastructure.Persistence.Repositories;
using InfrastructureTests.Fixtures;

namespace InfrastructureTests.Tests.Repositories;

public sealed class ClientRepositoryTests(PostgresFixture postgresFixture) : RepositoryTestBase(postgresFixture)
{
    private IClientRepository ClientRepository => Get<IClientRepository>();

    [Fact]
    public void GetNextIdReturnsDistinctValues() =>
        Assert.NotEqual(ClientRepository.GetNextId().Value, ClientRepository.GetNextId().Value);

    [Fact]
    public void GetByIdReturnsAggregate()
    {
        User user = SeedUser();
        Client client = Client.Create(ClientRepository.GetNextId(), user.Id).Value;
        ClientRepository.Add(client);
        Assert.Equal(user.Id, ClientRepository.GetById(client.Id).UserId);
    }

    [Fact]
    public void FindByIdUnknownReturnsNull() =>
        Assert.Null(ClientRepository.FindById(new ClientId(Guid.NewGuid())));

    [Fact]
    public void GetByIdUnknownThrowsEntityNotFoundException()
    {
        EntityNotFoundException ex =
            Assert.Throws<EntityNotFoundException>(() => ClientRepository.GetById(new ClientId(Guid.NewGuid())));
        Assert.Equal(typeof(Client), ex.EntityType);
    }

    [Fact]
    public void GetAllByIdReturnsMatchingClients()
    {
        User u1 = SeedUser("c1");
        User u2 = SeedUser("c2");
        Client a = Client.Create(ClientRepository.GetNextId(), u1.Id).Value;
        Client b = Client.Create(ClientRepository.GetNextId(), u2.Id).Value;
        ClientRepository.Add(a);
        ClientRepository.Add(b);
        List<Client> list = ClientRepository.GetAllById([a.Id, b.Id]).ToList();
        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.UserId.Equals(u1.Id));
        Assert.Contains(list, x => x.UserId.Equals(u2.Id));
    }

    [Fact]
    public void SaveUpdatesUserId()
    {
        User u1 = SeedUser("a");
        User u2 = SeedUser("b");
        Client client = Client.Create(ClientRepository.GetNextId(), u1.Id).Value;
        ClientRepository.Add(client);
        ClientRepository.Save(Client.Create(client.Id, u2.Id).Value);
        Assert.Equal(u2.Id, ClientRepository.GetById(client.Id).UserId);
    }

    [Fact]
    public void SaveUnknownThrows()
    {
        User user = SeedUser();
        Assert.Throws<EntityNotFoundException>(() =>
            ClientRepository.Save(Client.Create(new ClientId(Guid.NewGuid()), user.Id).Value));
    }

    [Fact]
    public void DeleteRemovesClient()
    {
        User user = SeedUser();
        Client client = Client.Create(ClientRepository.GetNextId(), user.Id).Value;
        ClientRepository.Add(client);
        Assert.NotNull(ClientRepository.FindById(client.Id));
        ClientRepository.Delete(client);
        Assert.Null(ClientRepository.FindById(client.Id));
    }

    [Fact]
    public void DeleteMissingIsNoop()
    {
        User user = SeedUser();
        ClientRepository.Delete(Client.Create(new ClientId(Guid.NewGuid()), user.Id).Value);
    }
}