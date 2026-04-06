using ApplicationLayer.Auth;
using ApplicationLayer.Server.Create;
using ApplicationLayer.VoiceChannels.Create;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Errors;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.VoiceChannels;

public sealed class CreateVoiceChannelCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    [Fact]
    public async Task MediatorCreatesVoiceChannelAndPersistsItInServer()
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
        Result<CreatedVoiceChannelDto> result = await Mediator.Send(
            new CreateVoiceChannelCommand(serverGuid, "Lobby", false),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Equal("Lobby", result.Value.Name);
        Assert.Equal(serverGuid, result.Value.ServerId);
        Assert.False(result.Value.IsPrivate);
        IVoiceChannelRepository voiceChannelRepo = GetService<IVoiceChannelRepository>();
        VoiceChannel? channel = voiceChannelRepo.FindById(new VoiceChannelId(result.Value.Id));
        Assert.NotNull(channel);
        Assert.Equal("Lobby", channel!.Name);
        Assert.Equal(new ServerId(serverGuid), channel.ServerId);
        IServerRepository serverRepo = GetService<IServerRepository>();
        Server? server = serverRepo.FindById(new ServerId(serverGuid));
        Assert.NotNull(server);
        Assert.Contains(channel.Id, server!.VoiceChannels);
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
        Result<CreatedVoiceChannelDto> result = await Mediator.Send(
            new CreateVoiceChannelCommand(createServerResult.Value.Id, "   ", false),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
    }
    
    [Fact]
    public async Task MediatorReturnsFailureWhenCurrentUserIsNotServerOwner()
    {
        UserId ownerId = new(Guid.NewGuid());
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty });
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        ServerId serverId = new(Guid.NewGuid());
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
        Result<CreatedVoiceChannelDto> result = await Mediator.Send(
            new CreateVoiceChannelCommand(serverId.Value, "Lobby", false),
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
                new CreateVoiceChannelCommand(Guid.NewGuid(), "Lobby", false),
                TestContext.Current.CancellationToken));
    }
    
    [Fact]
    public async Task MediatorThrowsWhenCurrentUserMissingInDatabase()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(
                new CreateVoiceChannelCommand(Guid.NewGuid(), "Lobby", false),
                TestContext.Current.CancellationToken));
    }
}