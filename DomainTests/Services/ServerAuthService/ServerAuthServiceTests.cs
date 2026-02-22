using Domain;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Services.ServerAuthService;
using Domain.Utils;
using Microsoft.Extensions.DependencyInjection;

public class ServerAuthServiceTests
{
    public ServerAuthServiceTests()
    {
        DomainEventPublisher.Init(
            new ServiceCollection()
                .BuildServiceProvider()
        );
    }

    [Fact]
    public void ServerRequestAccessFailNotServerMember()
    {
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username"
        ).Value;
        var serverId = new ServerId(Guid.NewGuid());
        Server server = Server.Create(
            serverId,
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;
        Result<List<ServerPermission>> serverAuthResult = new ServerAuthService().Authorize(server, user);
        Assert.True(serverAuthResult.IsFailure);
        Assert.Equal("Пользователь не находится на данном сервере.", serverAuthResult.Error);
    }

    [Fact]
    public void ServerRequestAccessSuccess()
    {
        var serverId = new ServerId(Guid.NewGuid());
        Server server = Server.Create(
            serverId,
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username",
            servers: new List<ServerId>() { server.Id }
        ).Value;
        var result = new ServerAuthService().Authorize(server, user);
        Assert.True(result.IsSuccess);
    }
}