using Domain;
using Domain.Aggregates.InviteLinkAggregate;
using Domain.Aggregates.ServerAggregate;
using Domain.Aggregates.UserAggregate;
using Domain.Factories;
using Domain.Repositories;
using Domain.Services;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Test.Domain.Services.ServerModule;

public class ServerJoinByLinkTests
{
    public ServerJoinByLinkTests()
    {
        DomainEventPublisher.Init(new ServiceCollection().BuildServiceProvider());
    }

    [Fact]
    public void Test1()
    {
        var serverRepo = new Mock<IServerRepository>();
        var serverMembershipService = new Mock<IServerMembershipService>();

        var serverId = new ServerId(Guid.NewGuid());
        var userId = new UserId(Guid.NewGuid());

        var server = new Server(
            serverId,
            userId,
            "server1"
        );
        serverRepo
        .Setup(x => x.getById(server.Id))
        .Returns(() => server);

        serverMembershipService
        .Setup(x => x.getMemberCount(server.Id))
        .Returns(() => 1000);

        var user = new User(
            userId,
            "user1",
            null
        );

        user.JoinServer(server);

        InviteLink invite = new InviteLinkFactory().Create(
            new InviteLinkId(Guid.NewGuid()),
            server,
            user,
            DateTime.Now.AddDays(-1)
        );

        ServerService serverService = new ServerService(
            serverRepo.Object,
            serverMembershipService.Object,
            null,
            null,
            null,
            null
        );

        var ex = Assert.Throws<Exception>(() => serverService.JoinByLink(
            invite,
            user
        ));
        Assert.Equal(ex.Message, "Приглашение истекло.");
    }

    [Fact]
    public void Test2()
    {
        var serverRepo = new Mock<IServerRepository>();
        var serverMembershipService = new Mock<IServerMembershipService>();

        var serverId = new ServerId(Guid.NewGuid());
        var userId = new UserId(Guid.NewGuid());

        var server = new Server(
            serverId,
            userId,
            "server1"
        );
        serverRepo
        .Setup(x => x.getById(server.Id))
        .Returns(() => server);

        serverMembershipService
        .Setup(x => x.getMemberCount(server.Id))
        .Returns(() => 200000);

        var user = new User(
            userId,
            "user1",
            null
        );

        user.JoinServer(server);

        InviteLink invite = new InviteLinkFactory().Create(
            new InviteLinkId(Guid.NewGuid()),
            server,
            user,
            null
        );

        ServerService serverService = new ServerService(
            serverRepo.Object,
            serverMembershipService.Object,
            null,
            null,
            null,
            null
        );

        var ex = Assert.Throws<Exception>(() => serverService.JoinByLink(
            invite,
            user
        ));
        Assert.Equal(ex.Message, "Сервер не может иметь более 200000 участников.");
    }

    [Fact]
    public void Test3()
    {
        var serverRepo = new Mock<IServerRepository>();
        var serverMembershipService = new Mock<IServerMembershipService>();

        var serverId = new ServerId(Guid.NewGuid());
        var userId = new UserId(Guid.NewGuid());

        var server = new Server(
            serverId,
            userId,
            "server1"
        );
        serverRepo
        .Setup(x => x.getById(server.Id))
        .Returns(() => server);

        serverMembershipService
        .Setup(x => x.getMemberCount(server.Id))
        .Returns(() => 200000);

        var user = new User(
            userId,
            "user1",
            null
        );

        ServerService serverService = new ServerService(
            serverRepo.Object,
            serverMembershipService.Object,
            null,
            null,
            null,
            null
        );

        var ex = Assert.Throws<Exception>(() =>
        {
            InviteLink invite = new InviteLinkFactory().Create(
            new InviteLinkId(Guid.NewGuid()),
            server,
            user,
            null
        );
        });
        Assert.Equal(ex.Message, "Пользователь не может создать приглашение на данном сервере.");
    }

    [Fact]
    public void Test4()
    {
        var serverRepo = new Mock<IServerRepository>();
        var serverMembershipService = new Mock<IServerMembershipService>();

        var serverId = new ServerId(Guid.NewGuid());
        var userId = new UserId(Guid.NewGuid());

        var server = new Server(
            serverId,
            userId,
            "server1"
        );
        serverRepo
        .Setup(x => x.getById(server.Id))
        .Returns(() => server);

        serverMembershipService
        .Setup(x => x.getMemberCount(server.Id))
        .Returns(() => 1000);

        var user = new User(
            userId,
            "user1",
            null
        );

        user.JoinServer(server);
        Enumerable.Repeat(
        new Server(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            ""
        ), 199).ToList().ForEach(s =>
        {
            user.JoinServer(s);
        });

        InviteLink invite = new InviteLinkFactory().Create(
            new InviteLinkId(Guid.NewGuid()),
            server,
            user,
            null
        );

        ServerService serverService = new ServerService(
            serverRepo.Object,
            serverMembershipService.Object,
            null,
            null,
            null,
            null
        );

        var ex = Assert.Throws<Exception>(() => serverService.JoinByLink(
            invite,
            user
        ));
        Assert.Equal("Пользователь не может быть участником более 200 серверов.",ex.Message);
    }
}