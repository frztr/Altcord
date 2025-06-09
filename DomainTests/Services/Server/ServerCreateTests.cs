using Domain;
using Domain.Aggregates.ServerAggregate;
using Domain.Aggregates.UserAggregate;
using Domain.Repositories;
using Domain.Services;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Test.Domain.Services.ServerModule;

public class ServerCreateTests
{
    public ServerCreateTests()
    {
        DomainEventPublisher.Init(
            new ServiceCollection().BuildServiceProvider()
        );
    }

    [Fact]
    public void Test1()
    {
        var servList = new List<Server>();
        var serverRepository = new Mock<IServerRepository>();
        serverRepository.Setup(x => x.Add(It.IsAny<Server>())).Callback<Server>(s =>
        {
            servList.Add(s);
        });

        var serverMembershipService = new Mock<IServerMembershipService>();

        ServerService serverService = new ServerService(
            serverRepository.Object,
            serverMembershipService.Object,
            null,
            null,
            null,
            null
        );

        var user = new User(
            new UserId(Guid.NewGuid()),
            "user1",
            "avatar.png");

        serverService.CreateServer(user, "serverName");
        Assert.Contains("serverName", servList.Select(x => x.Name));
    }

    [Fact]
    public void Test2()
    {
        var servList = new List<Server>();
        var serverRepository = new Mock<IServerRepository>();
        serverRepository.Setup(x => x.Add(It.IsAny<Server>())).Callback<Server>(s =>
        {
            servList.Add(s);
        });

        var userId = new UserId(Guid.NewGuid());

        var servers = Enumerable.Repeat(new Server(
            new ServerId(Guid.NewGuid()),
            userId,
            "server"), 20
        );

        var serverIds = servers.Select(x => x.Id).ToList();

        var user = new User(
            userId,
            "user1",
            "avatar.png")
        {
            Servers = serverIds
        };

        serverRepository
        .Setup(x => x.getByIds(serverIds))
        .Returns(servers);

        var serverMembershipService = new Mock<IServerMembershipService>();

        ServerService serverService = new ServerService(
            serverRepository.Object,
            serverMembershipService.Object,
            null,
            null,
            null,
            null
        );

        var ex = Assert.Throws<Exception>(() =>
        {
            serverService.CreateServer(user, "serverName");
        });

        Assert.Equal("Пользователь не может создать более 20 серверов.", ex.Message);
    }

    [Fact]
    public void Test3()
    {
        var servList = new List<Server>();
        var serverRepository = new Mock<IServerRepository>();
        serverRepository.Setup(x => x.Add(It.IsAny<Server>())).Callback<Server>(s =>
        {
            servList.Add(s);
        });

        var userId = new UserId(Guid.NewGuid());

        var servers = Enumerable.Repeat(new Server(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "server"), 200
        );

        var serverIds = servers.Select(x => x.Id).ToList();

        var user = new User(
            userId,
            "user1",
            "avatar.png")
        {
            Servers = serverIds
        };

        serverRepository
        .Setup(x => x.getByIds(serverIds))
        .Returns(servers);

        var serverMembershipService = new Mock<IServerMembershipService>();

        ServerService serverService = new ServerService(
            serverRepository.Object,
            serverMembershipService.Object,
            null,
            null,
            null,
            null
        );

        var ex = Assert.Throws<Exception>(() =>
        {
            serverService.CreateServer(user, "serverName");
        });

        Assert.Equal("Пользователь не может быть участником более 200 серверов.", ex.Message);
    }
}