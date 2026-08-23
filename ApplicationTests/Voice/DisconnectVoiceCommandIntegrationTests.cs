using ApplicationLayer.Auth;
using ApplicationLayer.Voice.Disconnect;
using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.Group;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;
using Testing.Fixtures;

namespace ApplicationTests.Voice;

public sealed class DisconnectVoiceCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    IClientRepository ClientRepository => GetService<IClientRepository>();

    ICallRepository CallRepository => GetService<ICallRepository>();
    IRoomRepository RoomRepository => GetService<IRoomRepository>();

    [Fact]
    public async Task DisconnectFromVoiceChannelSetsClientVoiceChatNull()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        ServerId serverId = new(Guid.NewGuid());
        Guid voiceChannelId = Guid.NewGuid();
        ClientId clientId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = userId, Name = "u1", Avatar = string.Empty });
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
        Result result = await Mediator.Send(
            new DisconnectVoiceCommand(clientId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess, result.Error);
        Client? loadedClient = ClientRepository.FindById(clientId);
        Assert.NotNull(loadedClient);
        Assert.Null(loadedClient!.VoiceChatId);
    }

    [Fact]
    public async Task DisconnectFromCallWhenSingleClientEndsCallAndClearsRoomActiveCall()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        GroupId groupId = new(Guid.NewGuid());
        CallId callId = new(Guid.NewGuid());
        ClientId clientId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = userId, Name = "u1", Avatar = string.Empty });
        Db.Groups.Add(new GroupEntity
        {
            Id = groupId.Value,
            ActiveCallId = callId,
            Users = [new GroupUserEntity { GroupId = groupId.Value, UserId = userId }]
        });
        Db.Calls.Add(new CallEntity
        {
            Id = callId,
            Status = CallStatus.Active,
            DateTimeBegan = DateTime.UtcNow,
            RoomRef = new RoomRefEntity { RoomId = groupId.Value, RoomKind = RoomKindEntity.Group },
            Clients =
            [
                new CallClientEntity
                {
                    CallId = callId,
                    ClientId = clientId.Value,
                    UserId = userId.Value
                }
            ]
        });
        Db.Clients.Add(new ClientEntity
        {
            Id = clientId,
            UserId = userId,
            CurrentVoiceChatKind = VoiceChatKindEntity.Call,
            CurrentVoiceChatId = callId.Value
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new DisconnectVoiceCommand(clientId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess, result.Error);
        Client? loadedClient = ClientRepository.FindById(clientId);
        Assert.NotNull(loadedClient);
        Assert.Null(loadedClient!.VoiceChatId);
        var loadedCall = CallRepository.GetById(callId);
        Assert.Equal(CallStatus.Ended, loadedCall.CallStatus);
        var loadedRoom = RoomRepository.GetById(groupId);
        Assert.Null(loadedRoom.ActiveCallId);
    }

    [Fact]
    public async Task DisconnectFromCallWithAnotherUserLeavesCallAndCallEnded()
    {
        UserId actorUserId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId otherUserId = new(Guid.NewGuid());
        GroupId groupId = new(Guid.NewGuid());
        CallId callId = new(Guid.NewGuid());
        ClientId actorClientId = new(Guid.NewGuid());
        ClientId otherClientId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = actorUserId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = otherUserId, Name = "other", Avatar = string.Empty });
        Db.Groups.Add(new GroupEntity
        {
            Id = groupId.Value,
            ActiveCallId = callId,
            Users =
            [
                new GroupUserEntity { GroupId = groupId.Value, UserId = actorUserId },
                new GroupUserEntity { GroupId = groupId.Value, UserId = otherUserId }
            ]
        });
        Db.Calls.Add(new CallEntity
        {
            Id = callId,
            Status = CallStatus.Active,
            DateTimeBegan = DateTime.UtcNow,
            RoomRef = new RoomRefEntity { RoomId = groupId.Value, RoomKind = RoomKindEntity.Group },
            Clients =
            [
                new CallClientEntity
                {
                    CallId = callId,
                    ClientId = actorClientId.Value,
                    UserId = actorUserId.Value
                },
                new CallClientEntity
                {
                    CallId = callId,
                    ClientId = otherClientId.Value,
                    UserId = otherUserId.Value
                }
            ]
        });
        Db.Clients.AddRange(
            new ClientEntity
            {
                Id = actorClientId,
                UserId = actorUserId,
                CurrentVoiceChatKind = VoiceChatKindEntity.Call,
                CurrentVoiceChatId = callId.Value
            },
            new ClientEntity
            {
                Id = otherClientId,
                UserId = otherUserId,
                CurrentVoiceChatKind = VoiceChatKindEntity.Call,
                CurrentVoiceChatId = callId.Value
            });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new DisconnectVoiceCommand(actorClientId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess, result.Error);
        Client? loadedActor = ClientRepository.FindById(actorClientId);
        Client? loadedOther = ClientRepository.FindById(otherClientId);
        Assert.NotNull(loadedActor);
        Assert.NotNull(loadedOther);
        Assert.Null(loadedActor!.VoiceChatId);
        Assert.Null(loadedOther!.VoiceChatId);
        Call loadedCall = CallRepository.GetById(callId);
        Assert.Equal(CallStatus.Ended, loadedCall.CallStatus);
        var loadedRoom = RoomRepository.GetById(groupId);
        Assert.Null(loadedRoom.ActiveCallId);
    }

    [Fact]
    public async Task DisconnectWhenClientNotConnectedReturnsFailure()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        ClientId clientId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = userId, Name = "u1", Avatar = string.Empty });
        Db.Clients.Add(new ClientEntity
        {
            Id = clientId,
            UserId = userId,
            CurrentVoiceChatKind = VoiceChatKindEntity.None,
            CurrentVoiceChatId = null
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new DisconnectVoiceCommand(clientId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Клиент не подключен к голосовому чату.", result.Error);
    }
}