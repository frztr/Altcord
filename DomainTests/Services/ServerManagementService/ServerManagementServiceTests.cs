using Domain;
using Domain.Aggregates.InviteLink;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Events.Server;
using Domain.Repositories;
using Domain.Services;
using Domain.Services.InviteLink;
using Domain.Services.ServerManagement;
using Domain.Utils;
using Moq;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

namespace DomainTests.Services.ServerManagementService;

public class ServerManagementServiceTests : TestBedWithDI<TestFixture>
{
    [Inject]
    private Domain.Services.ServerManagement.ServerManagementService ServerManagementService { get; set; } = null!;

    [Inject] private Mock<IServerRepository> ServerRepository { get; set; } = null!;

    [Inject] private Mock<IServerMembershipService> ServerMembershipService { get; set; } = null!;

    [Inject] private Mock<IDomainEventSink> DomainEventSink { get; set; } = null!;

    [Inject] private Mock<ITextChannelRepository> TextChannelRepository { get; set; } = null!;

    [Inject] private Mock<IVoiceChannelRepository> VoiceChannelRepository { get; set; } = null!;

    [Inject]
    private Domain.Services.ChannelManagement.ChannelManagementService ChannelManagementService { get; set; } = null!;

    public ServerManagementServiceTests(ITestOutputHelper testOutputHelper, TestFixture fixture) : base(
        testOutputHelper, fixture)
    {
        ServerRepository
            .Setup(x => x.GetNextId())
            .Returns(() => new ServerId(Guid.NewGuid()));
    }

    [Fact]
    public void ServerCreateSuccess()
    {
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "user1",
            "avatar.png").Value;

        Server server = ServerManagementService.CreateServer(user, "serverName").Value;
        Assert.Contains(server.Id, user.Servers);
        Assert.Equal("serverName", server.Name);
    }

    [Fact]
    public void ServerCreateFailUserTooManyOwnServers()
    {
        var servList = new List<Server>();
        ServerRepository
            .Setup(x => x.Add(It.IsAny<Server>()))
            .Callback<Server>(s => { servList.Add(s); });

        var userId = new UserId(Guid.NewGuid());

        var servers = Enumerable.Repeat(Server.Create(
                new ServerId(Guid.NewGuid()),
                userId,
                "server").Value, 20
        );

        var serverIds = servers.Select(x => x.Id).ToList();

        var user = User.Create(
            userId,
            "user1",
            "avatar.png",
            servers: serverIds
        ).Value;

        ServerRepository
            .Setup(x => x.GetAllById(serverIds))
            .Returns(servers);

        Result<Server> createServerResult = ServerManagementService.CreateServer(user, "serverName");

        Assert.True(createServerResult.IsFailure);
        Assert.Equal("Пользователь не может создать более 20 серверов.", createServerResult.Error);
    }

    [Fact]
    public void ServerCreateFailTooManyServersParticipation()
    {
        var servList = new List<Server>();
        ServerRepository.Setup(x => x.Add(It.IsAny<Server>())).Callback<Server>(s => { servList.Add(s); });

        var userId = new UserId(Guid.NewGuid());

        var servers = Enumerable.Repeat(Server.Create(
                new ServerId(Guid.NewGuid()),
                new UserId(Guid.NewGuid()),
                "server").Value, 200
        );

        var serverIds = servers.Select(x => x.Id).ToList();

        var user = User.Create(
            userId,
            "user1",
            "avatar.png",
            servers: serverIds
        ).Value;

        ServerRepository
            .Setup(x => x.GetAllById(serverIds))
            .Returns(servers);

        Guid guid = Guid.NewGuid();
        ServerRepository
            .Setup(x => x.GetNextId())
            .Returns(() => new ServerId(guid));

        Result createServerResult = ServerManagementService.CreateServer(user, "serverName");

        Assert.True(createServerResult.IsFailure);
        Assert.Equal("Пользователь не может быть участником более 200 серверов.", createServerResult.Error);
    }

    [Fact]
    public void ServerDeletingFailOnlyHostPermission()
    {
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "user",
            null
        ).Value;
        Server server = Server.Create(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "server"
        ).Value;

        Result<DeleteServerResult> result =
            ServerManagementService.DeleteServer(user, new DeleteServerContext(server, [], [], []));
        Assert.True(result.IsFailure);
        Assert.Equal("Сервер может удалить только владелец сервера.", result.Error);
    }

    [Fact]
    public void ServerDeletingSuccess()
    {
        var serverId = new ServerId(Guid.NewGuid());
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "user",
            servers: new List<ServerId>() { }
        ).Value;
        Server server = Server.Create(
            serverId,
            user.Id,
            "server"
        ).Value;

        Result<DeleteServerResult> result =
            ServerManagementService.DeleteServer(user, new DeleteServerContext(server, [], [], []));
        Assert.True(result.IsSuccess);
        Assert.Same(server, result.Value.DeletedServer);
        Assert.Empty(result.Value.DeletedVoiceChannels);
        Assert.Empty(result.Value.DeletedTextChannels);
        Assert.Empty(result.Value.DisconnectedClients);
        DomainEventSink.Verify(
            s => s.Enqueue(It.Is<ServerDeletedEvent>(e => e.ServerId.Equals(server.Id))),
            Times.Once);
    }

    [Fact]
    public void ServerDeletingSuccessWithTextAndVoiceChannelsNoVoiceClients()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "owner",
            servers: [serverId]
        ).Value;
        Server server = Server.Create(serverId, user.Id, "server").Value;
        TextChannelRepository.Setup(x => x.GetNextId())
            .Returns(() => new TextChannelId(Guid.NewGuid()));
        VoiceChannelRepository.Setup(x => x.GetNextId())
            .Returns(() => new VoiceChannelId(Guid.NewGuid()));
        ServerRepository.Setup(x => x.GetById(serverId)).Returns(() => server);
        TextChannel text = ChannelManagementService.CreateTextChannel(user, server, "text").Value;
        VoiceChannel voice = ChannelManagementService.CreateVoiceChannel(user, server, "voice").Value;
        var ctx = new DeleteServerContext(server, [voice], [text], []);
        Result<DeleteServerResult> result = ServerManagementService.DeleteServer(user, ctx);
        Assert.True(result.IsSuccess);
        Assert.Empty(server.TextChannels);
        Assert.Empty(server.VoiceChannels);
        Assert.Equal(2, result.Value.DeletedVoiceChannels.Count + result.Value.DeletedTextChannels.Count);
        Assert.Contains(voice.Id, result.Value.DeletedVoiceChannels.Select(v => v.Id));
        Assert.Contains(text.Id, result.Value.DeletedTextChannels.Select(t => t.Id));
        Assert.Empty(result.Value.DisconnectedClients);
    }

    [Fact]
    public void JoinServerFailInviteExpired()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        UserId userId = new UserId(Guid.NewGuid());

        Server server = Server.Create(
            serverId,
            userId,
            "server1"
        ).Value;
        ServerRepository
            .Setup(x => x.GetById(server.Id))
            .Returns(() => server);

        ServerMembershipService
            .Setup(x => x.GetMemberCount(server.Id))
            .Returns(() => 1000);

        User user = User.Create(
            userId,
            "user1",
            null,
            servers: new List<ServerId>() { server.Id }
        ).Value;

        InviteLink invite = new InviteLinkService(
            new Domain.Services.ServerAuth.ServerAuthService()
        ).CreateInviteLink(
            new InviteLinkId(Guid.NewGuid()),
            server,
            user,
            DateTime.UtcNow.AddDays(-1)
        ).Value;

        Result joinByLinkResult = ServerManagementService.JoinByLink(
            invite,
            user
        );
        Assert.True(joinByLinkResult.IsFailure);
        Assert.Equal("Приглашение истекло.", joinByLinkResult.Error);
    }

    [Fact]
    public void JoinServerFailTooManyMembers()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        UserId userId = new UserId(Guid.NewGuid());

        Server server = Server.Create(
            serverId,
            userId,
            "server1"
        ).Value;

        ServerRepository
            .Setup(x => x.GetById(server.Id))
            .Returns(() => server);

        User user = User.Create(
            userId,
            "user1",
            null
        ).Value;

        user.JoinServer(server);

        ServerMembershipService
            .Setup(x => x.GetMemberCount(server.Id))
            .Returns(() => 200000);

        InviteLink invite = new InviteLinkService(
            new Domain.Services.ServerAuth.ServerAuthService()
        ).CreateInviteLink(
            new InviteLinkId(Guid.NewGuid()),
            server,
            user,
            null
        ).Value;

        Result joinResult = ServerManagementService.JoinByLink(
            invite,
            User.Create(
                new UserId(Guid.NewGuid()),
                "user2",
                null
            ).Value
        );
        Assert.True(joinResult.IsFailure);
        Assert.Equal("Сервер не может иметь более 200000 участников.", joinResult.Error);
    }

    [Fact]
    public void ServerCreateInviteFailNotServerMember()
    {
        var serverId = new ServerId(Guid.NewGuid());
        var userId = new UserId(Guid.NewGuid());

        Server server = Server.Create(
            serverId,
            userId,
            "server1"
        ).Value;
        ServerRepository
            .Setup(x => x.GetById(server.Id))
            .Returns(() => server);

        ServerMembershipService
            .Setup(x => x.GetMemberCount(server.Id))
            .Returns(() => 200000);

        var user = User.Create(
            userId,
            "user1",
            null
        ).Value;

        Result<InviteLink> createInviteLinkResult = new InviteLinkService(
            new Domain.Services.ServerAuth.ServerAuthService()
        ).CreateInviteLink(
            new InviteLinkId(Guid.NewGuid()),
            server,
            user,
            null
        );
        Assert.True(createInviteLinkResult.IsFailure);
        Assert.Equal("Пользователь не находится на данном сервере.", createInviteLinkResult.Error);
    }

    [Fact]
    public void JoinServerFailTooManyServerParticipation()
    {
        var serverId = new ServerId(Guid.NewGuid());
        var userId = new UserId(Guid.NewGuid());

        Server server = Server.Create(
            serverId,
            userId,
            "server1"
        ).Value;
        ServerRepository
            .Setup(x => x.GetById(server.Id))
            .Returns(() => server);

        ServerMembershipService
            .Setup(x => x.GetMemberCount(server.Id))
            .Returns(() => 1000);

        var user = User.Create(
            userId,
            "user1",
            null,
            servers: Enumerable.Repeat(
                new ServerId(Guid.NewGuid()),
                200
            ).ToList()
        ).Value;

        var serverMember = User.Create(
            new UserId(Guid.NewGuid()),
            "username",
            servers: [server.Id]
        ).Value;

        InviteLink invite = new InviteLinkService(
            new Domain.Services.ServerAuth.ServerAuthService()
        ).CreateInviteLink(
            new InviteLinkId(Guid.NewGuid()),
            server,
            serverMember,
            null
        ).Value;

        Result joinResult = ServerManagementService.JoinByLink(
            invite,
            user
        );
        Assert.True(joinResult.IsFailure);
        Assert.Equal("Пользователь не может быть участником более 200 серверов.", joinResult.Error);
    }

    [Fact]
    public void JoinServerSuccess()
    {
        var serverId = new ServerId(Guid.NewGuid());
        InviteLink inviteLink = InviteLink.Create(
            new InviteLinkId(Guid.NewGuid()),
            serverId,
            DateTime.UtcNow.AddDays(1)
        ).Value;
        var user = User.Create(
            new UserId(Guid.NewGuid()),
            "username"
        ).Value;

        Server server = Server.Create(
            serverId,
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;

        ServerRepository
            .Setup(x => x.GetById(serverId))
            .Returns(() => server);

        ServerMembershipService
            .Setup(x => x.GetMemberCount(serverId))
            .Returns(() => 10);


        ServerManagementService.JoinByLink(
            inviteLink,
            user
        );
        Assert.Contains(inviteLink.ServerId, user.Servers);
    }
}