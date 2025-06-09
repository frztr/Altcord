using Domain.Aggregates.ServerAggregate;
using Domain.Aggregates.UserAggregate;
using Domain.Repositories;
using Domain.Services;
using Moq;

namespace Test.Domain.Services.ServerModule;

public class ServerDeletedTests
{
    [Fact]
    public void Test1()
    {
        User user = new User(
            new UserId(Guid.NewGuid()),
            "user",
            null
        );
        Server server = new Server(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "server"
        );

        ServerService serverService = new ServerService(
            new Mock<IServerRepository>().Object,
            new Mock<IServerMembershipService>().Object,
            null,
            null,
            null,
            null
        );

        var ex = Assert.Throws<Exception>(() => serverService.DeleteServer(user, server));
        Assert.Equal("Сервер может удалить только владелец сервера.", ex.Message);
    }
}