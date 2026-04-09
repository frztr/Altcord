using ApplicationLayer.Auth;
using ApplicationLayer.Server.JoinByLink;
using Domain.Aggregates.InviteLink;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Testing.Fixtures;

namespace ApplicationTests.Servers;

public sealed class JoinServerByLinkCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private IUserRepository UserRepo => GetService<IUserRepository>();

    [Fact]
    public async Task MediatorJoinsServerByValidInviteLink()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId ownerId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        InviteLinkId inviteId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        Db.Users.Add(new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty });
        Db.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild"
        });
        Db.Set<UserServerMembershipEntity>().Add(new UserServerMembershipEntity
        {
            UserId = ownerId,
            ServerId = serverId
        });
        Db.InviteLinks.Add(new InviteLinkEntity
        {
            Id = inviteId,
            ServerId = serverId,
            Expired = DateTime.UtcNow.AddHours(1)
        });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new JoinServerByLinkCommand(inviteId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        bool hasMembership = await Db.Set<UserServerMembershipEntity>()
            .AnyAsync(x => x.UserId == actorId && x.ServerId == serverId);
        Assert.True(hasMembership);
        User? actor = UserRepo.FindById(actorId);
        Assert.NotNull(actor);
        Assert.Contains(serverId, actor!.Servers);
    }

    [Fact]
    public async Task MediatorReturnsFailureWhenInviteExpired()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId ownerId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        InviteLinkId inviteId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        Db.Users.Add(new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty });
        Db.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild"
        });
        Db.Set<UserServerMembershipEntity>().Add(new UserServerMembershipEntity
        {
            UserId = ownerId,
            ServerId = serverId
        });
        Db.InviteLinks.Add(new InviteLinkEntity
        {
            Id = inviteId,
            ServerId = serverId,
            Expired = DateTime.UtcNow.AddMinutes(-1)
        });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new JoinServerByLinkCommand(inviteId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Приглашение истекло.", result.Error);
        bool hasMembership = await Db.Set<UserServerMembershipEntity>()
            .AnyAsync(x => x.UserId == actorId && x.ServerId == serverId);
        Assert.False(hasMembership);
    }

    [Fact]
    public async Task MediatorReturnsFailureWhenUserAlreadyMember()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId ownerId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        InviteLinkId inviteId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        Db.Users.Add(new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty });
        Db.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild"
        });
        Db.Set<UserServerMembershipEntity>().AddRange(
            new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId },
            new UserServerMembershipEntity { UserId = actorId, ServerId = serverId }
        );
        Db.InviteLinks.Add(new InviteLinkEntity
        {
            Id = inviteId,
            ServerId = serverId,
            Expired = DateTime.UtcNow.AddHours(1)
        });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new JoinServerByLinkCommand(inviteId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Пользователь уже член сервера.", result.Error);
    }

    [Fact]
    public async Task MediatorThrowsWhenInviteNotFound()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(
                new JoinServerByLinkCommand(Guid.NewGuid()),
                TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task MediatorThrowsWhenCurrentUserMissingInDatabase()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(
                new JoinServerByLinkCommand(Guid.NewGuid()),
                TestContext.Current.CancellationToken));
    }
}