using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using InfrastructureTests.Fixtures;

namespace InfrastructureTests.Tests.Repositories;

public sealed class ServerRepositoryTests(PostgresFixture postgresFixture) : RepositoryTestBase(postgresFixture)
{
    private IServerRepository ServerRepository => Get<IServerRepository>();

    [Fact]
    public void AddThenFindByIdLoadsOwnerAndName()
    {
        User owner = SeedUser("owner");
        ServerId id = ServerRepository.GetNextId();
        Server server = Server.Create(id, owner.Id, "guild").Value;
        ServerRepository.Add(server);
        Server? loaded = ServerRepository.FindById(id);
        Assert.NotNull(loaded);
        Assert.Equal("guild", loaded!.Name);
        Assert.Equal(owner.Id, loaded.Owner);
    }

    [Fact]
    public void SaveUpdatesName()
    {
        User owner = SeedUser();
        Server server = Server.Create(ServerRepository.GetNextId(), owner.Id, "old").Value;
        ServerRepository.Add(server);
        Assert.True(server.SetName("new").IsSuccess);
        ServerRepository.Save(server);
        Assert.Equal("new", ServerRepository.GetById(server.Id).Name);
    }

    [Fact]
    public void GetNextIdReturnsDistinctValues() =>
        Assert.NotEqual(ServerRepository.GetNextId().Value, ServerRepository.GetNextId().Value);


    [Fact]
    public void FindByIdUnknownReturnsNull() =>
        Assert.Null(ServerRepository.FindById(new ServerId(Guid.NewGuid())));

    [Fact]
    public void GetByIdUnknownThrowsEntityNotFoundException()
    {
        EntityNotFoundException ex =
            Assert.Throws<EntityNotFoundException>(() => ServerRepository.GetById(new ServerId(Guid.NewGuid())));
        Assert.Equal(typeof(Server), ex.EntityType);
    }

    [Fact]
    public void GetAllByIdReturnsMatchingServers()
    {
        User owner = SeedUser();
        Server a = Server.Create(ServerRepository.GetNextId(), owner.Id, "a").Value;
        Server b = Server.Create(ServerRepository.GetNextId(), owner.Id, "b").Value;
        ServerRepository.Add(a);
        ServerRepository.Add(b);
        List<string> names = ServerRepository.GetAllById([a.Id, b.Id])
            .Select(s => s.Name)
            .OrderBy(x => x)
            .ToList();
        Assert.Equal(["a", "b"], names);
    }

    [Fact]
    public void SaveUnknownThrows()
    {
        User owner = SeedUser();
        Assert.Throws<EntityNotFoundException>(() =>
            ServerRepository.Save(Server.Create(new ServerId(Guid.NewGuid()), owner.Id, "x").Value));
    }

    [Fact]
    public void DeleteRemovesServerWithoutChannels()
    {
        User owner = SeedUser();
        Server server = Server.Create(ServerRepository.GetNextId(), owner.Id, "gone").Value;
        ServerRepository.Add(server);
        Assert.NotNull(ServerRepository.FindById(server.Id));
        ServerRepository.Delete(server);
        Assert.Null(ServerRepository.FindById(server.Id));
    }

    [Fact]
    public void DeleteMissingIsNoop()
    {
        User owner = SeedUser();
        ServerRepository.Delete(Server.Create(new ServerId(Guid.NewGuid()), owner.Id, "x").Value);
    }
}