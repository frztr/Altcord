using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Errors;
using Domain.Repositories;
using InfrastructureTests.Fixtures;

namespace InfrastructureTests.Tests.Repositories;

public sealed class VoiceChannelRepositoryTests(PostgresFixture postgresFixture) : RepositoryTestBase(postgresFixture)
{
    private IVoiceChannelRepository VoiceChannelRepository => Get<IVoiceChannelRepository>();

    [Fact]
    public void AddThenFindByIdRoundTrips()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        VoiceChannelId id = VoiceChannelRepository.GetNextId();
        VoiceChannel channel = VoiceChannel.Create(id, "lobby", server.Id).Value;
        VoiceChannelRepository.Add(channel);
        VoiceChannel? loaded = VoiceChannelRepository.FindById(id);
        Assert.NotNull(loaded);
        Assert.Equal("lobby", loaded!.Name);
        Assert.Equal(server.Id, loaded.ServerId);
    }

    [Fact]
    public void GetNextIdReturnsDistinctValues() =>
        Assert.NotEqual(VoiceChannelRepository.GetNextId().Value, VoiceChannelRepository.GetNextId().Value);

    [Fact]
    public void GetByIdReturnsAggregate()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        VoiceChannel ch = VoiceChannel.Create(VoiceChannelRepository.GetNextId(), "vc", server.Id).Value;
        VoiceChannelRepository.Add(ch);
        Assert.Equal("vc", VoiceChannelRepository.GetById(ch.Id).Name);
    }

    [Fact]
    public void FindByIdUnknownReturnsNull() =>
        Assert.Null(VoiceChannelRepository.FindById(new VoiceChannelId(Guid.NewGuid())));

    [Fact]
    public void GetByIdUnknownThrowsEntityNotFoundException()
    {
        EntityNotFoundException ex = Assert.Throws<EntityNotFoundException>(() =>
            VoiceChannelRepository.GetById(new VoiceChannelId(Guid.NewGuid())));
        Assert.Equal(typeof(VoiceChannel), ex.EntityType);
    }

    [Fact]
    public void GetAllByIdReturnsMatchingChannels()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        VoiceChannel a = VoiceChannel.Create(VoiceChannelRepository.GetNextId(), "a", server.Id).Value;
        VoiceChannel b = VoiceChannel.Create(VoiceChannelRepository.GetNextId(), "b", server.Id).Value;
        VoiceChannelRepository.Add(a);
        VoiceChannelRepository.Add(b);
        List<string> names = VoiceChannelRepository.GetAllById([a.Id, b.Id])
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
        VoiceChannel ch = VoiceChannel.Create(VoiceChannelRepository.GetNextId(), "old", server.Id).Value;
        VoiceChannelRepository.Add(ch);
        Assert.True(ch.SetName("new").IsSuccess);
        VoiceChannelRepository.Save(ch);
        Assert.Equal("new", VoiceChannelRepository.GetById(ch.Id).Name);
    }

    [Fact]
    public void SaveUnknownThrows()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        Assert.Throws<EntityNotFoundException>(() =>
            VoiceChannelRepository.Save(VoiceChannel.Create(new VoiceChannelId(Guid.NewGuid()), "x", server.Id).Value));
    }

    [Fact]
    public void DeleteRemovesChannel()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        VoiceChannel ch = VoiceChannel.Create(VoiceChannelRepository.GetNextId(), "del", server.Id).Value;
        VoiceChannelRepository.Add(ch);
        Assert.NotNull(VoiceChannelRepository.FindById(ch.Id));
        VoiceChannelRepository.Delete(ch);
        Assert.Null(VoiceChannelRepository.FindById(ch.Id));
    }

    [Fact]
    public void DeleteMissingIsNoop()
    {
        User owner = SeedUser();
        Server server = SeedServer(owner.Id);
        VoiceChannelRepository.Delete(VoiceChannel.Create(new VoiceChannelId(Guid.NewGuid()), "x", server.Id).Value);
    }
}