using Domain.Aggregates.InviteLink;
using Domain.Errors;
using Domain.Repositories;
using Testing.Fixtures;

namespace InfrastructureTests.Tests.Repositories;

public sealed class InviteLinkRepositoryTests(PostgresFixture postgresFixture)
    : RepositoryTestBase(postgresFixture)
{
    private IInviteLinkRepository InviteLinkRepository => Get<IInviteLinkRepository>();

    [Fact]
    public void AddThenFindByIdRoundTrips()
    {
        var owner = SeedUser("owner");
        var server = SeedServer(owner.Id);
        InviteLink link = InviteLink.Create(
            InviteLinkRepository.GetNextId(),
            server.Id,
            DateTime.UtcNow.AddHours(2)
        ).Value;
        InviteLinkRepository.Add(link);
        InviteLink? loaded = InviteLinkRepository.FindById(link.Id);
        Assert.NotNull(loaded);
        Assert.Equal(link.Id, loaded.Id);
        Assert.Equal(server.Id, loaded.ServerId);
        Assert.Equal(link.Expired, loaded.Expired);
    }

    [Fact]
    public void SaveUpdatesExpiration()
    {
        var owner = SeedUser("owner");
        var server = SeedServer(owner.Id);
        InviteLink link = InviteLink.Create(
            InviteLinkRepository.GetNextId(),
            server.Id,
            DateTime.UtcNow.AddHours(1)
        ).Value;
        InviteLinkRepository.Add(link);
        DateTime newExpiration = DateTime.UtcNow.AddDays(2);
        InviteLink updated = InviteLink.Create(link.Id, link.ServerId, newExpiration).Value;
        InviteLinkRepository.Save(updated);
        InviteLink reloaded = InviteLinkRepository.GetById(link.Id);
        Assert.Equal(newExpiration, reloaded.Expired);
    }

    [Fact]
    public void GetNextIdReturnsDistinctValues() =>
        Assert.NotEqual(InviteLinkRepository.GetNextId().Value, InviteLinkRepository.GetNextId().Value);

    [Fact]
    public void FindByIdUnknownReturnsNull() =>
        Assert.Null(InviteLinkRepository.FindById(new InviteLinkId(Guid.NewGuid())));

    [Fact]
    public void GetByIdUnknownThrowsEntityNotFoundException()
    {
        EntityNotFoundException ex =
            Assert.Throws<EntityNotFoundException>(() =>
                InviteLinkRepository.GetById(new InviteLinkId(Guid.NewGuid())));
        Assert.Equal(typeof(InviteLink), ex.EntityType);
    }

    [Fact]
    public void GetAllByIdReturnsMatchingLinks()
    {
        var owner = SeedUser("owner");
        var server = SeedServer(owner.Id);
        InviteLink a = InviteLink.Create(InviteLinkRepository.GetNextId(), server.Id, null).Value;
        InviteLink b = InviteLink.Create(InviteLinkRepository.GetNextId(), server.Id, DateTime.UtcNow.AddMinutes(10))
            .Value;
        InviteLinkRepository.Add(a);
        InviteLinkRepository.Add(b);
        List<InviteLinkId> ids = InviteLinkRepository.GetAllById([a.Id, b.Id])
            .Select(x => x.Id)
            .OrderBy(x => x.Value)
            .ToList();
        Assert.Equal(2, ids.Count);
        Assert.Contains(a.Id, ids);
        Assert.Contains(b.Id, ids);
    }

    [Fact]
    public void SaveUnknownThrows()
    {
        var owner = SeedUser("owner");
        var server = SeedServer(owner.Id);
        InviteLink unknown = InviteLink.Create(new InviteLinkId(Guid.NewGuid()), server.Id, null).Value;
        Assert.Throws<EntityNotFoundException>(() => InviteLinkRepository.Save(unknown));
    }

    [Fact]
    public void DeleteRemovesInviteLink()
    {
        var owner = SeedUser("owner");
        var server = SeedServer(owner.Id);
        InviteLink link = InviteLink.Create(InviteLinkRepository.GetNextId(), server.Id, null).Value;
        InviteLinkRepository.Add(link);
        Assert.NotNull(InviteLinkRepository.FindById(link.Id));
        InviteLinkRepository.Delete(link);
        Assert.Null(InviteLinkRepository.FindById(link.Id));
    }

    [Fact]
    public void DeleteMissingIsNoop()
    {
        var owner = SeedUser("owner");
        var server = SeedServer(owner.Id);
        InviteLink missing = InviteLink.Create(new InviteLinkId(Guid.NewGuid()), server.Id, null).Value;
        InviteLinkRepository.Delete(missing);
    }
}