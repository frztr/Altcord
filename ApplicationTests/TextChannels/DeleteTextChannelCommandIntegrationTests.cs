using ApplicationLayer.Auth;
using ApplicationLayer.TextChannels.Delete;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.TextChannels;

public sealed class DeleteTextChannelCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    ITextChannelRepository TextChannelRepo => GetService<ITextChannelRepository>();
    IServerRepository ServerRepo => GetService<IServerRepository>();
    
    [Fact]
    public async Task MediatorDeletesTextChannelAndRemovesItFromServer()
    {
        UserId ownerId = GetService<ICurrentUser>().GetRequiredUserId();
        ServerId serverId = new(Guid.NewGuid());
        Guid textChannelGuid = Guid.NewGuid();
        var owner = new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty };
        owner.Servers.Add(new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId });
        var server = new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild"
        };
        server.TextChannels.Add(new TextChannelEntity
        {
            Id = textChannelGuid,
            ServerId = serverId,
            Name = "general",
            IsPrivate = false,
            Server = server
        });
        Db.Users.Add(owner);
        Db.Servers.Add(server);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new DeleteTextChannelCommand(textChannelGuid),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Null(TextChannelRepo.FindById(new TextChannelId(textChannelGuid)));
        Server? loadedServer = ServerRepo.FindById(serverId);
        Assert.NotNull(loadedServer);
        Assert.DoesNotContain(new TextChannelId(textChannelGuid), loadedServer!.TextChannels);
    }
    
    [Fact]
    public async Task MediatorReturnsFailureWhenCurrentUserIsNotServerOwner()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId ownerId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Guid textChannelGuid = Guid.NewGuid();
        var actor = new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty };
        actor.Servers.Add(new UserServerMembershipEntity { UserId = actorId, ServerId = serverId });
        var owner = new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty };
        owner.Servers.Add(new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId });
        var server = new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild"
        };
        server.TextChannels.Add(new TextChannelEntity
        {
            Id = textChannelGuid,
            ServerId = serverId,
            Name = "general",
            IsPrivate = false,
            Server = server
        });
        Db.Users.Add(actor);
        Db.Users.Add(owner);
        Db.Servers.Add(server);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new DeleteTextChannelCommand(textChannelGuid),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Пользователь не может управлять каналами на данном сервере.", result.Error);
        Assert.NotNull(TextChannelRepo.FindById(new TextChannelId(textChannelGuid)));
    }
    [Fact]
    public async Task MediatorThrowsWhenTextChannelNotFound()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = userId, Name = "owner", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(new DeleteTextChannelCommand(Guid.NewGuid()), TestContext.Current.CancellationToken));
    }
    [Fact]
    public async Task MediatorThrowsWhenCurrentUserMissingInDatabase()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(new DeleteTextChannelCommand(Guid.NewGuid()), TestContext.Current.CancellationToken));
    }
}