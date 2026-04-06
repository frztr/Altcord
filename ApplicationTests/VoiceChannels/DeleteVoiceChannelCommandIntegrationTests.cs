using ApplicationLayer.Auth;
using ApplicationLayer.VoiceChannels.Delete;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Errors;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.VoiceChannels;

public sealed class DeleteVoiceChannelCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    IVoiceChannelRepository voiceRepo => GetService<IVoiceChannelRepository>();
    IServerRepository serverRepo => GetService<IServerRepository>();

    IClientRepository clientRepo => GetService<IClientRepository>();


    [Fact]
    public async Task MediatorDeletesVoiceChannelAndDisconnectsActiveClients()
    {
        UserId ownerId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId memberId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Guid voiceChannelGuid = Guid.NewGuid();
        ClientId clientId = new(Guid.NewGuid());
        var owner = new UserEntity { Id = ownerId, Name = "owner", Avatar = string.Empty };
        owner.Servers.Add(new UserServerMembershipEntity { UserId = ownerId, ServerId = serverId });
        var member = new UserEntity { Id = memberId, Name = "member", Avatar = string.Empty };
        member.Servers.Add(new UserServerMembershipEntity { UserId = memberId, ServerId = serverId });
        var server = new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerId,
            Name = "Guild"
        };
        var voiceChannel = new VoiceChannelEntity
        {
            Id = voiceChannelGuid,
            ServerId = serverId,
            Name = "Lobby",
            IsPrivate = false,
            Server = server
        };
        voiceChannel.ActiveClients.Add(new VoiceChannelClientEntity
        {
            VoiceChannelId = voiceChannelGuid,
            ClientId = clientId,
            UserId = memberId
        });
        Db.Users.Add(owner);
        Db.Users.Add(member);
        Db.Clients.Add(new ClientEntity
        {
            Id = clientId,
            UserId = memberId,
            CurrentVoiceChatKind = VoiceChatKindEntity.VoiceChannel,
            CurrentVoiceChatId = voiceChannelGuid
        });
        server.VoiceChannels.Add(voiceChannel);
        Db.Servers.Add(server);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new DeleteVoiceChannelCommand(voiceChannelGuid),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Null(voiceRepo.FindById(new VoiceChannelId(voiceChannelGuid)));
        Server? loadedServer = serverRepo.FindById(serverId);
        Assert.NotNull(loadedServer);
        Assert.DoesNotContain(new VoiceChannelId(voiceChannelGuid), loadedServer!.VoiceChannels);
        Client? loadedClient = clientRepo.FindById(clientId);
        Assert.NotNull(loadedClient);
        Assert.Null(loadedClient!.VoiceChatId);
    }

    [Fact]
    public async Task MediatorReturnsFailureWhenCurrentUserIsNotServerOwner()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId ownerId = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        Guid voiceChannelGuid = Guid.NewGuid();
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
        server.VoiceChannels.Add(new VoiceChannelEntity
        {
            Id = voiceChannelGuid,
            ServerId = serverId,
            Name = "Lobby",
            IsPrivate = false,
            Server = server
        });
        Db.Users.Add(actor);
        Db.Users.Add(owner);
        Db.Servers.Add(server);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new DeleteVoiceChannelCommand(voiceChannelGuid),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Пользователь не может управлять каналами на данном сервере.", result.Error);
        Assert.NotNull(voiceRepo.FindById(new VoiceChannelId(voiceChannelGuid)));
    }

    [Fact]
    public async Task MediatorThrowsWhenVoiceChannelNotFound()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = userId, Name = "owner", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(new DeleteVoiceChannelCommand(Guid.NewGuid()), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task MediatorThrowsWhenCurrentUserMissingInDatabase()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(new DeleteVoiceChannelCommand(Guid.NewGuid()), TestContext.Current.CancellationToken));
    }
}