using ApplicationLayer.Auth;
using ApplicationLayer.Voice.Connect;
using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.Group;
using Domain.Aggregates.Room;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Entities.VoiceChat;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;
using Testing.Fixtures;

namespace ApplicationTests.Voice;

public sealed class ConnectVoiceCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private IUserRepository UserRepository => GetService<IUserRepository>();
    private IClientRepository ClientRepository => GetService<IClientRepository>();
    private IRoomRepository RoomRepository => GetService<IRoomRepository>();

    private ICallRepository CallRepository => GetService<ICallRepository>();

    [Fact]
    public async Task ConnectToGroupRoomWithoutCallSucceedsWithToken()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        User user = User.Create(userId, "voice-user", string.Empty).Value;
        UserRepository.Add(user);
        ClientId clientId = ClientRepository.GetNextId();
        Client client = Client.Create(clientId, userId).Value;
        ClientRepository.Add(client);
        GroupId groupId = RoomRepository.GetNextGroupId();
        Domain.Aggregates.Group.Group group = Domain.Aggregates.Group.Group.Create(groupId, [userId], activeCall: null)
            .Value;
        RoomRepository.Add(group);
        Result<ConnectVoiceResponse> result = await Mediator.Send(
            new ConnectVoiceCommand(clientId.Value, groupId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.False(string.IsNullOrWhiteSpace(result.Value.Token));
        Assert.Equal("ws://127.0.0.1:7880", result.Value.LiveKitUrl);

        IRoom room = RoomRepository.GetById(groupId);
        Assert.NotNull(room);
        Assert.Equal(room.ActiveCallId!.Value, result.Value.VoiceChatId);
    }

    [Fact]
    public async Task TargetRoomWithoutActiveCallStartsNewCall()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Guid groupId = Guid.NewGuid();
        ClientId clientId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = userId, Name = "u1", Avatar = string.Empty });
        Db.Groups.Add(new GroupEntity
        {
            Id = groupId,
            ActiveCallId = null,
            Users =
            [
                new GroupUserEntity { GroupId = groupId, UserId = userId }
            ]
        });
        Db.Clients.Add(new ClientEntity
        {
            Id = clientId,
            UserId = userId,
            CurrentVoiceChatKind = VoiceChatKindEntity.None,
            CurrentVoiceChatId = null
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<ConnectVoiceResponse> r = await Mediator.Send(
            new ConnectVoiceCommand(clientId.Value, groupId),
            TestContext.Current.CancellationToken);
        Assert.True(r.IsSuccess);
        Assert.NotEqual(Guid.Empty, r.Value.VoiceChatId);
        Assert.False(string.IsNullOrWhiteSpace(r.Value.Token));
    }

    [Fact]
    public async Task TargetRoomWithActiveCallJoinsExistingCall()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Guid groupId = Guid.NewGuid();
        CallId callId = new(Guid.NewGuid());
        ClientId clientId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = userId, Name = "u1", Avatar = string.Empty });
        Db.Groups.Add(new GroupEntity
        {
            Id = groupId,
            ActiveCallId = callId,
            Users = [new GroupUserEntity { GroupId = groupId, UserId = userId }]
        });
        Db.Calls.Add(new CallEntity
        {
            Id = callId,
            Status = CallStatus.ACTIVE,
            DateTimeBegan = DateTime.UtcNow,
            RoomRef = new RoomRefEntity { RoomId = groupId, RoomKind = RoomKindEntity.Group },
            Clients = []
        });
        Db.Clients.Add(new ClientEntity
        {
            Id = clientId,
            UserId = userId,
            CurrentVoiceChatKind = VoiceChatKindEntity.None,
            CurrentVoiceChatId = null
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<ConnectVoiceResponse> r = await Mediator.Send(
            new ConnectVoiceCommand(clientId.Value, groupId),
            TestContext.Current.CancellationToken);
        Assert.True(r.IsSuccess);
        Assert.Equal(callId.Value, r.Value.VoiceChatId);
    }

    [Fact]
    public async Task AlreadyInTargetVoiceChatReturnsLiveKitOnly()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        ServerId serverId = new(Guid.NewGuid());
        Guid voiceChannelId = Guid.NewGuid();
        ClientId clientId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = userId, Name = "u1", Avatar = string.Empty });
        Db.Set<UserServerMembershipEntity>()
            .Add(new UserServerMembershipEntity { UserId = userId, ServerId = serverId });
        Db.Servers.Add(new ServerEntity
        {
            Id = serverId,
            OwnerUserId = userId,
            Name = "Guild",
            VoiceChannels =
            [
                new VoiceChannelEntity
                {
                    Id = voiceChannelId,
                    ServerId = serverId,
                    Name = "Lobby",
                    IsPrivate = false
                }
            ]
        });
        Db.Clients.Add(new ClientEntity
        {
            Id = clientId,
            UserId = userId,
            CurrentVoiceChatKind = VoiceChatKindEntity.VoiceChannel,
            CurrentVoiceChatId = voiceChannelId
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<ConnectVoiceResponse> r = await Mediator.Send(
            new ConnectVoiceCommand(clientId.Value, voiceChannelId),
            TestContext.Current.CancellationToken);
        Assert.True(r.IsSuccess);
        Assert.Equal(voiceChannelId, r.Value.VoiceChatId);
    }

    [Fact]
    public async Task PreviousVoiceChatMissingReturnsFailure()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Guid currentVoiceChatId = Guid.NewGuid();
        ClientId clientId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = userId, Name = "u1", Avatar = string.Empty });
        Db.Clients.Add(new ClientEntity
        {
            Id = clientId,
            UserId = userId,
            CurrentVoiceChatKind = VoiceChatKindEntity.Call,
            CurrentVoiceChatId = currentVoiceChatId
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<ConnectVoiceResponse> r = await Mediator.Send(
            new ConnectVoiceCommand(clientId.Value, Guid.NewGuid()),
            TestContext.Current.CancellationToken);
        Assert.True(r.IsFailure);
        Assert.Equal("Не удалось восстановить текущее голосовое подключение клиента.", r.Error);
    }

    [Fact]
    public async Task FromVoiceChannelToGroupRoomWithoutCallSucceeds()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        ServerId serverId = new(Guid.NewGuid());
        Guid voiceChannelId = Guid.NewGuid();
        Guid groupId = Guid.NewGuid();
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
        Db.Groups.Add(new GroupEntity
        {
            Id = groupId,
            ActiveCallId = null,
            Users = [new GroupUserEntity { GroupId = groupId, UserId = userId }]
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<ConnectVoiceResponse> r = await Mediator.Send(
            new ConnectVoiceCommand(clientId.Value, groupId),
            TestContext.Current.CancellationToken);
        Assert.True(r.IsSuccess, r.Error);
        Assert.NotEqual(Guid.Empty, r.Value.VoiceChatId);
    }

    [Fact]
    public async Task TargetIsCallIdResolvesRoomAndJoins()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Guid groupId = Guid.NewGuid();
        CallId callId = new(Guid.NewGuid());
        ClientId clientId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = userId, Name = "u1", Avatar = string.Empty });
        Db.Groups.Add(new GroupEntity
        {
            Id = groupId,
            ActiveCallId = callId,
            Users = [new GroupUserEntity { GroupId = groupId, UserId = userId }]
        });
        Db.Calls.Add(new CallEntity
        {
            Id = callId,
            Status = CallStatus.ACTIVE,
            DateTimeBegan = DateTime.UtcNow,
            RoomRef = new RoomRefEntity { RoomId = groupId, RoomKind = RoomKindEntity.Group },
            Clients = []
        });
        Db.Clients.Add(new ClientEntity
        {
            Id = clientId,
            UserId = userId,
            CurrentVoiceChatKind = VoiceChatKindEntity.None,
            CurrentVoiceChatId = null
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<ConnectVoiceResponse> r = await Mediator.Send(
            new ConnectVoiceCommand(clientId.Value, callId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(r.IsSuccess);
        Assert.Equal(callId.Value, r.Value.VoiceChatId);
    }

    [Fact]
    public async Task SecondDeviceJoinsWhenFirstClientAlreadyInActiveCall()
    {
        UserId userId = GetService<ICurrentUser>().GetRequiredUserId();
        Guid groupId = Guid.NewGuid();
        CallId callId = new(Guid.NewGuid());
        ClientId clientA = new(Guid.NewGuid());
        ClientId clientB = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = userId, Name = "u1", Avatar = string.Empty });
        Db.Groups.Add(new GroupEntity
        {
            Id = groupId,
            ActiveCallId = callId,
            Users = [new GroupUserEntity { GroupId = groupId, UserId = userId }]
        });
        Db.Calls.Add(new CallEntity
        {
            Id = callId,
            Status = CallStatus.ACTIVE,
            DateTimeBegan = DateTime.UtcNow,
            RoomRef = new RoomRefEntity { RoomId = groupId, RoomKind = RoomKindEntity.Group },
            Clients =
            [
                new CallClientEntity
                {
                    CallId = callId,
                    ClientId = clientA.Value,
                    UserId = userId.Value
                }
            ]
        });
        Db.Clients.AddRange(
            new ClientEntity
            {
                Id = clientA,
                UserId = userId,
                CurrentVoiceChatKind = VoiceChatKindEntity.Call,
                CurrentVoiceChatId = callId.Value
            },
            new ClientEntity
            {
                Id = clientB,
                UserId = userId,
                CurrentVoiceChatKind = VoiceChatKindEntity.None,
                CurrentVoiceChatId = null
            });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<ConnectVoiceResponse> response = await Mediator.Send(
            new ConnectVoiceCommand(clientB.Value, groupId),
            TestContext.Current.CancellationToken);
        Assert.True(response.IsSuccess, response.Error);
        Assert.Equal(callId.Value, response.Value.VoiceChatId);
        Client _clientA = ClientRepository.GetById(clientA);
        Client _clientB = ClientRepository.GetById(clientB);
        Assert.Null(_clientA.VoiceChatId);
        Assert.Equal(_clientB.VoiceChatId.Value, response.Value.VoiceChatId);
        List<ClientId> clients =
            ((IVoiceChat)CallRepository.GetById(callId)).Clients.Select(x => x.ClientId).ToList();
        Assert.Contains(clientB, clients);
    }
}