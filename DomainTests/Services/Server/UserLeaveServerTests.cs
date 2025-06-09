using Domain.Aggregates.ServerAggregate;
using Domain.Aggregates.UserAggregate;
using Domain.Events;

namespace Test.Domain.Services.ServerModule;

public class UserLeaveServerTests
{
    [Fact]
    public void Test1()
    {
        User user = new User(
            new UserId(Guid.NewGuid()),
            "user",
            "avatar.png"
        );

        Server server = new Server(
        new ServerId(Guid.NewGuid()),
        new UserId(Guid.NewGuid()),
        "server");

        var ex = Assert.Throws<Exception>(() => user.LeaveServer(server));
        Assert.Equal("Пользователь не является членом сервера.", ex.Message);
    }

    [Fact]
    public void Test2()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        User user = new User(
            new UserId(Guid.NewGuid()),
            "user",
            "avatar.png"
        )
        {
            Servers = new List<ServerId>() { serverId }
        };

        Server server = new Server(
        serverId,
        user.Id,
        "server");

        var ex = Assert.Throws<Exception>(() => user.LeaveServer(server));
        Assert.Equal("Владелец сервера не может покинуть сервер.", ex.Message);
    }

    [Fact]
    public void Test3()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        User user = new User(
            new UserId(Guid.NewGuid()),
            "user",
            "avatar.png"
        )
        {
            Servers = new List<ServerId>() { serverId }
        };

        Server server = new Server(
        serverId,
        new UserId(Guid.NewGuid()),
        "server");

        user.LeaveServer(server);
        Assert.DoesNotContain(serverId, user.Servers);
    }
}