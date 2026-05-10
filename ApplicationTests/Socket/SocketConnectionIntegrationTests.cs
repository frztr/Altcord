using ApplicationLayer.Auth;
using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Socket.Register;
using ApplicationLayer.Socket.Unregister;
using ApplicationLayer.Voice;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Testing.DependencyInjection;
using Testing.Fixtures;

namespace ApplicationTests.Socket;

public sealed class SocketConnectionIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    ISocketSessionService SocketSessionService => GetService<ISocketSessionService>();
    IVoiceChannelRepository VoiceChannelRepository => GetService<IVoiceChannelRepository>();
    IVoiceParticipantControlService VoiceParticipantControlService => GetService<IVoiceParticipantControlService>();

    [Fact]
    public async Task RegisterFailsWhenConnectionIdMissing()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = userId, Name = "u", Avatar = string.Empty });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new RegisterClientCommand("   "),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("ConnectionId is required.", result.Error);
    }

    [Fact]
    public async Task RegisterPersistsClientAndBindsConnection()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = userId, Name = "u", Avatar = string.Empty });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        const string connectionId = "conn-register-1";
        Result result = await Mediator.Send(
            new RegisterClientCommand(connectionId),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        int clientCount = await Db.Clients.CountAsync(c => c.UserId == userId, TestContext.Current.CancellationToken);
        Assert.Equal(1, clientCount);
        IReadOnlyCollection<string> connections = SocketSessionService.GetUserConnections(userId);
        Assert.Single(connections);
        Assert.Contains(connectionId, connections);
    }

    [Fact]
    public async Task UnregisterFailsWhenConnectionIdMissing()
    {
        Result result = await Mediator.Send(
            new UnregisterClientCommand(""),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("ConnectionId is required.", result.Error);
    }

    [Fact]
    public async Task UnregisterDeletesClientAndUnbindsConnection()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = userId, Name = "u", Avatar = string.Empty });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        const string connectionId = "conn-unregister-1";
        Result register = await Mediator.Send(
            new RegisterClientCommand(connectionId),
            TestContext.Current.CancellationToken);
        Assert.True(register.IsSuccess);
        Assert.Equal(1, await Db.Clients.CountAsync(TestContext.Current.CancellationToken));
        Result unregister = await Mediator.Send(
            new UnregisterClientCommand(connectionId),
            TestContext.Current.CancellationToken);
        Assert.True(unregister.IsSuccess);
        Assert.Equal(0, await Db.Clients.CountAsync(TestContext.Current.CancellationToken));
        ISocketSessionService sessions = GetService<ISocketSessionService>();
        Assert.Empty(sessions.GetUserConnections(userId));
    }

    [Fact]
    public async Task UnregisterWhenClientInVoiceChannelDisconnectsFromVoiceThenDeletesClient()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        ServerId serverId = new(Guid.NewGuid());
        Guid voiceChannelId = Guid.NewGuid();
        ClientId clientId = new(Guid.NewGuid());
        const string connectionId = "conn-unregister-voice-1";
        Db.Users.Add(new UserEntity { Id = userId, Name = "u", Avatar = string.Empty });
        Db.Set<UserServerMembershipEntity>()
            .Add(new UserServerMembershipEntity { UserId = userId, ServerId = serverId });
        Db.Clients.Add(new ClientEntity
        {
            Id = clientId,
            UserId = userId,
            CurrentVoiceChatKind = VoiceChatKindEntity.VoiceChannel,
            CurrentVoiceChatId = voiceChannelId
        });
        var server = new ServerEntity
        {
            Id = serverId,
            OwnerUserId = userId,
            Name = "Guild"
        };
        server.VoiceChannels.Add(new VoiceChannelEntity
        {
            Id = voiceChannelId,
            ServerId = serverId,
            Name = "Lobby",
            IsPrivate = false,
            Server = server,
            ActiveClients =
            [
                new VoiceChannelClientEntity
                {
                    VoiceChannelId = voiceChannelId,
                    ClientId = clientId
                }
            ]
        });
        Db.Servers.Add(server);
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        SocketSessionService.Bind(connectionId, clientId, userId);
        Result unregister = await Mediator.Send(
            new UnregisterClientCommand(connectionId),
            TestContext.Current.CancellationToken);
        Assert.True(unregister.IsSuccess, unregister.Error);
        Assert.Equal(0, await Db.Clients.CountAsync(TestContext.Current.CancellationToken));
        var loadedChannel = VoiceChannelRepository.GetById(new VoiceChannelId(voiceChannelId));
        Assert.Empty(loadedChannel.Clients);
        Assert.Empty(SocketSessionService.GetUserConnections(userId));
        Assert.IsType<TestServiceCollectionExtensions.RecordingVoiceParticipantControlService>(
            VoiceParticipantControlService);
        Assert.Single(
            (VoiceParticipantControlService as TestServiceCollectionExtensions.RecordingVoiceParticipantControlService)!
            .Calls);
    }
}