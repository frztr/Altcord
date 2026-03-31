using Domain.Aggregates.Server;
using InfrastructureTests.Fixtures;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;

namespace InfrastructureTests.Tests.Repositories;

public sealed class TextChannelRepositoryTests(PostgresFixture postgresFixture) : RepositoryTestBase(postgresFixture)
{
    private ITextChannelRepository TextChannelRepository => Get<ITextChannelRepository>();

    [Fact]
    public void GetNextIdReturnsDistinctValues() =>
        Assert.NotEqual(TextChannelRepository.GetNextId().Value, TextChannelRepository.GetNextId().Value);

    [Fact]
    public void AddThenFindByIdRoundTrips()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        TextChannelId id = TextChannelRepository.GetNextId();
        TextChannel channel = TextChannel.Create(id, "general", server.Id).Value;
        TextChannelRepository.Add(channel);
        TextChannel? loaded = TextChannelRepository.FindById(id);
        Assert.NotNull(loaded);
        Assert.Equal("general", loaded!.Name);
        Assert.Equal(server.Id, loaded.ServerId);
    }

    [Fact]
    public void GetByIdReturnsAggregate()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        TextChannel ch = TextChannel.Create(TextChannelRepository.GetNextId(), "c", server.Id).Value;
        TextChannelRepository.Add(ch);
        Assert.Equal("c", TextChannelRepository.GetById(ch.Id).Name);
    }

    [Fact]
    public void FindByIdUnknownReturnsNull() =>
        Assert.Null(TextChannelRepository.FindById(new TextChannelId(Guid.NewGuid())));

    [Fact]
    public void GetByIdUnknownThrowsEntityNotFoundException()
    {
        EntityNotFoundException ex = Assert.Throws<EntityNotFoundException>(() =>
            TextChannelRepository.GetById(new TextChannelId(Guid.NewGuid())));
        Assert.Equal(typeof(TextChannel), ex.EntityType);
    }

    [Fact]
    public void GetAllByIdReturnsMatchingChannels()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        TextChannel a = TextChannel.Create(TextChannelRepository.GetNextId(), "a", server.Id).Value;
        TextChannel b = TextChannel.Create(TextChannelRepository.GetNextId(), "b", server.Id).Value;
        TextChannelRepository.Add(a);
        TextChannelRepository.Add(b);
        List<String> names = TextChannelRepository.GetAllById([a.Id, b.Id])
            .Select(x => x.Name)
            .OrderBy(x => x)
            .ToList();
        Assert.Equal(["a", "b"], names);
    }

    [Fact]
    public void SaveUpdatesName()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        TextChannel ch = TextChannel.Create(TextChannelRepository.GetNextId(), "old", server.Id).Value;
        TextChannelRepository.Add(ch);
        Assert.True(ch.SetName("new").IsSuccess);
        TextChannelRepository.Save(ch);
        Assert.Equal("new", TextChannelRepository.GetById(ch.Id).Name);
    }

    [Fact]
    public void SaveUnknownThrows()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        Assert.Throws<EntityNotFoundException>(() =>
            TextChannelRepository.Save(TextChannel.Create(new TextChannelId(Guid.NewGuid()), "x", server.Id).Value));
    }

    [Fact]
    public void DeleteRemovesChannel()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        TextChannel ch = TextChannel.Create(TextChannelRepository.GetNextId(), "del", server.Id).Value;
        TextChannelRepository.Add(ch);
        Assert.NotNull(TextChannelRepository.FindById(ch.Id));
        TextChannelRepository.Delete(ch);
        Assert.Null(TextChannelRepository.FindById(ch.Id));
    }

    [Fact]
    public void DeleteMissingIsNoop()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        TextChannelRepository.Delete(TextChannel.Create(new TextChannelId(Guid.NewGuid()), "x", server.Id).Value);
    }
}