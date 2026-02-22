using Domain;
using Domain.Aggregates.InviteLink;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Repositories;
using Domain.Services;
using Domain.Services.InviteLinkService;
using Domain.Services.ServerAuthService;
using Domain.Utils;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace DomainTests.Services.ServerManagementService;

public class ServerManagementServiceTests
{
    private global::Domain.Services.ServerManagementService.ServerManagementService serverService;

    private Mock<IServerRepository> serverRepository;

    private Mock<IServerMembershipService> serverMembershipService;

    public ServerManagementServiceTests()
    {
        DomainEventPublisher.Init(
            new ServiceCollection()
                .BuildServiceProvider()
        );

        serverRepository = new Mock<IServerRepository>();
        serverRepository
            .Setup(x => x.GetNextId())
            .Returns(() => new ServerId(Guid.NewGuid()));
        serverMembershipService = new Mock<IServerMembershipService>();

        serverService = new global::Domain.Services.ServerManagementService.ServerManagementService(
            serverRepository.Object,
            serverMembershipService.Object
        );
    }

    [Fact]
    public void ServerCreateSuccess()
    {
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "user1",
            "avatar.png").Value;

        Server server = serverService.CreateServer(user, "serverName").Value;
        Assert.Contains(server.Id, user.Servers);
        Assert.Equal("serverName", server.Name);
    }

    [Fact]
    public void ServerCreateFailUserTooManyOwnServers()
    {
        var servList = new List<Server>();
        serverRepository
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

        serverRepository
            .Setup(x => x.GetAllById(serverIds))
            .Returns(servers);

        Result<Server> createServerResult = serverService.CreateServer(user, "serverName");

        Assert.True(createServerResult.IsFailure);
        Assert.Equal("Пользователь не может создать более 20 серверов.", createServerResult.Error);
    }

    [Fact]
    public void ServerCreateFailTooManyServersParticipation()
    {
        var servList = new List<Server>();
        serverRepository.Setup(x => x.Add(It.IsAny<Server>())).Callback<Server>(s => { servList.Add(s); });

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

        serverRepository
            .Setup(x => x.GetAllById(serverIds))
            .Returns(servers);

        Guid guid = Guid.NewGuid();
        serverRepository
            .Setup(x => x.GetNextId())
            .Returns(() => new ServerId(guid));

        Result createServerResult = serverService.CreateServer(user, "serverName");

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

        Result result = serverService.RequestDeletingServer(user, server);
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

        Result requestDeletingServerResult = serverService.RequestDeletingServer(user, server);
        Assert.True(requestDeletingServerResult.IsSuccess);
    }

    [Fact]
    public void JoinServerFailInviteExpired()
    {
        var serverMembershipService = new Mock<IServerMembershipService>();

        ServerId serverId = new ServerId(Guid.NewGuid());
        UserId userId = new UserId(Guid.NewGuid());

        Server server = Server.Create(
            serverId,
            userId,
            "server1"
        ).Value;
        serverRepository
            .Setup(x => x.GetById(server.Id))
            .Returns(() => server);

        serverMembershipService
            .Setup(x => x.GetMemberCount(server.Id))
            .Returns(() => 1000);

        User user = User.Create(
            userId,
            "user1",
            null,
            servers: new List<ServerId>() { server.Id }
        ).Value;

        InviteLink invite = new InviteLinkService(
            new ServerAuthService()
        ).CreateInviteLink(
            new InviteLinkId(Guid.NewGuid()),
            server,
            user,
            DateTime.Now.AddDays(-1)
        ).Value;

        Result joinByLinkResult = serverService.JoinByLink(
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

        serverRepository
            .Setup(x => x.GetById(server.Id))
            .Returns(() => server);

        User user = User.Create(
            userId,
            "user1",
            null
        ).Value;

        user.JoinServer(server);

        serverMembershipService
            .Setup(x => x.GetMemberCount(server.Id))
            .Returns(() => 200000);

        InviteLink invite = new InviteLinkService(
            new ServerAuthService()
        ).CreateInviteLink(
            new InviteLinkId(Guid.NewGuid()),
            server,
            user,
            null
        ).Value;

        Result joinResult = serverService.JoinByLink(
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
        var serverMembershipService = new Mock<IServerMembershipService>();

        var serverId = new ServerId(Guid.NewGuid());
        var userId = new UserId(Guid.NewGuid());

        Server server = Server.Create(
            serverId,
            userId,
            "server1"
        ).Value;
        serverRepository
            .Setup(x => x.GetById(server.Id))
            .Returns(() => server);

        serverMembershipService
            .Setup(x => x.GetMemberCount(server.Id))
            .Returns(() => 200000);

        var user = User.Create(
            userId,
            "user1",
            null
        ).Value;

        Result<InviteLink> createInviteLinkResult = new InviteLinkService(
            new ServerAuthService()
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
        var serverMembershipService = new Mock<IServerMembershipService>();

        var serverId = new ServerId(Guid.NewGuid());
        var userId = new UserId(Guid.NewGuid());

        Server server = Server.Create(
            serverId,
            userId,
            "server1"
        ).Value;
        serverRepository
            .Setup(x => x.GetById(server.Id))
            .Returns(() => server);

        serverMembershipService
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
            servers: new List<ServerId>() { server.Id }
        ).Value;

        InviteLink invite = new InviteLinkService(
            new ServerAuthService()
        ).CreateInviteLink(
            new InviteLinkId(Guid.NewGuid()),
            server,
            serverMember,
            null
        ).Value;

        Result joinResult = serverService.JoinByLink(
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
            DateTime.Now.AddDays(1)
        ).Value;
        var user = User.Create(
            new UserId(Guid.NewGuid()),
            "username"
        ).Value;
        var serverMembershipService = new Mock<IServerMembershipService>();

        Server server = Server.Create(
            serverId,
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;

        serverRepository
            .Setup(x => x.GetById(serverId))
            .Returns(() => server);

        serverMembershipService
            .Setup(x => x.GetMemberCount(serverId))
            .Returns(() => 10);


        serverService.JoinByLink(
            inviteLink,
            user
        );
        Assert.Contains(inviteLink.ServerId, user.Servers);
    }
}