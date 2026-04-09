using ApplicationLayer.Auth;
using ApplicationLayer.InviteLinks.Create;
using Domain.Aggregates.InviteLink;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.InviteLinks;

public sealed class CreateInviteLinkCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private IInviteLinkRepository InviteLinkRepo => GetService<IInviteLinkRepository>();

    [Fact]
    public async Task MediatorCreatesInviteLinkAndPersistsIt()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        ServerId serverId = new(Guid.NewGuid());
        DateTime expiresAt = DateTime.UtcNow.AddDays(2);
        Db.Users.Add(new UserEntity { Id = actorId, Name = "owner", Avatar = string.Empty });
        Db.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = actorId,
            Name = "Guild"
        });
        Db.Set<UserServerMembershipEntity>().Add(new UserServerMembershipEntity
        {
            UserId = actorId,
            ServerId = serverId
        });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result<CreatedInviteLinkDto> result = await Mediator.Send(
            new CreateInviteLinkCommand(serverId.Value, expiresAt),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Equal(serverId.Value, result.Value.ServerId);
        Assert.Equal(expiresAt, result.Value.Expired);
        InviteLink? persisted = InviteLinkRepo.FindById(new InviteLinkId(result.Value.InviteLinkId));
        Assert.NotNull(persisted);
        Assert.Equal(serverId, persisted!.ServerId);
        Assert.Equal(expiresAt, persisted.Expired);
    }

    [Fact]
    public async Task MediatorCreatesInviteLinkWithNullExpiration()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        ServerId serverId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = actorId, Name = "owner", Avatar = string.Empty });
        Db.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = actorId,
            Name = "Guild"
        });
        Db.Set<UserServerMembershipEntity>().Add(new UserServerMembershipEntity
        {
            UserId = actorId,
            ServerId = serverId
        });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result<CreatedInviteLinkDto> result = await Mediator.Send(
            new CreateInviteLinkCommand(serverId.Value, null),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Null(result.Value.Expired);
        InviteLink? persisted = InviteLinkRepo.FindById(new InviteLinkId(result.Value.InviteLinkId));
        Assert.NotNull(persisted);
        Assert.Null(persisted!.Expired);
    }

    [Fact]
    public async Task MediatorReturnsFailureWhenActorIsNotServerMember()
    {
        UserId ownerId = new(Guid.NewGuid());
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        ServerId serverId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty });
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        Db.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild"
        });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result<CreatedInviteLinkDto> result = await Mediator.Send(
            new CreateInviteLinkCommand(serverId.Value, DateTime.UtcNow.AddHours(1)),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Пользователь не находится на данном сервере.", result.Error);
    }

    [Fact]
    public async Task MediatorThrowsWhenServerNotFound()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "owner", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(
                new CreateInviteLinkCommand(Guid.NewGuid(), DateTime.UtcNow.AddHours(1)),
                TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task MediatorThrowsWhenCurrentUserMissingInDatabase()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(
                new CreateInviteLinkCommand(Guid.NewGuid(), DateTime.UtcNow.AddHours(1)),
                TestContext.Current.CancellationToken));
    }
}