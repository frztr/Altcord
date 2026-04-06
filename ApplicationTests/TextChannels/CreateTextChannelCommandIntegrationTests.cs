using ApplicationLayer.Auth;
using ApplicationLayer.Server.Create;
using ApplicationLayer.TextChannels.Create;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.TextChannels;

public sealed class CreateTextChannelCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    [Fact]
    public async Task MediatorCreatesTextChannelAndPersistsItInServer()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = userId, Name = "owner", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result<CreatedServerDto> createServerResult = await Mediator.Send(
            new CreateServerCommand("Guild"),
            TestContext.Current.CancellationToken);
        Assert.True(createServerResult.IsSuccess);
        Guid serverGuid = createServerResult.Value.Id;
        Result<CreatedTextChannelDto> result = await Mediator.Send(
            new CreateTextChannelCommand(serverGuid, "general", false),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Equal("general", result.Value.Name);
        Assert.Equal(serverGuid, result.Value.ServerId);
        Assert.False(result.Value.IsPrivate);
        ITextChannelRepository textChannelRepo = GetService<ITextChannelRepository>();
        TextChannel? channel = textChannelRepo.FindById(new TextChannelId(result.Value.Id));
        Assert.NotNull(channel);
        Assert.Equal("general", channel!.Name);
        Assert.Equal(new ServerId(serverGuid), channel.ServerId);
        IServerRepository serverRepo = GetService<IServerRepository>();
        Server? server = serverRepo.FindById(new ServerId(serverGuid));
        Assert.NotNull(server);
        Assert.Contains(channel.Id, server!.TextChannels);
    }
    
    [Fact]
    public async Task MediatorCreatesPrivateTextChannel()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = userId, Name = "owner", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result<CreatedServerDto> createServerResult = await Mediator.Send(
            new CreateServerCommand("Guild"),
            TestContext.Current.CancellationToken);
        Assert.True(createServerResult.IsSuccess);
        Result<CreatedTextChannelDto> result = await Mediator.Send(
            new CreateTextChannelCommand(createServerResult.Value.Id, "staff", true),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.True(result.Value.IsPrivate);
        ITextChannelRepository textChannelRepo = GetService<ITextChannelRepository>();
        TextChannel? channel = textChannelRepo.FindById(new TextChannelId(result.Value.Id));
        Assert.NotNull(channel);
        Assert.True(channel!.IsPrivate);
    }
    
    [Fact]
    public async Task MediatorReturnsFailureWhenNameInvalid()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = userId, Name = "owner", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result<CreatedServerDto> createServerResult = await Mediator.Send(
            new CreateServerCommand("Guild"),
            TestContext.Current.CancellationToken);
        Assert.True(createServerResult.IsSuccess);
        Result<CreatedTextChannelDto> result = await Mediator.Send(
            new CreateTextChannelCommand(createServerResult.Value.Id, "   ", false),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
    }
    
    [Fact]
    public async Task MediatorReturnsFailureWhenCurrentUserIsNotServerOwner()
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
        Db.Set<UserServerMembershipEntity>().Add(new UserServerMembershipEntity
        {
            UserId = actorId,
            ServerId = serverId
        });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result<CreatedTextChannelDto> result = await Mediator.Send(
            new CreateTextChannelCommand(serverId.Value, "general", false),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Пользователь не может управлять каналами на данном сервере.", result.Error);
    }
    
    [Fact]
    public async Task MediatorThrowsWhenServerNotFound()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = userId, Name = "owner", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(
                new CreateTextChannelCommand(Guid.NewGuid(), "general", false),
                TestContext.Current.CancellationToken));
    }
    
    [Fact]
    public async Task MediatorThrowsWhenCurrentUserMissingInDatabase()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(
                new CreateTextChannelCommand(Guid.NewGuid(), "general", false),
                TestContext.Current.CancellationToken));
    }
}