using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Services.ServerAuth;
using Domain.Utils;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

namespace DomainTests.Services.ServerAuthService;

public class ServerAuthServiceTests(ITestOutputHelper testOutputHelper, TestFixture fixture)
    : TestBedWithDI<TestFixture>(testOutputHelper, fixture)
{
    [Inject] private Domain.Services.ServerAuth.ServerAuthService ServerAuthService { get; set; } = null!;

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
        Result<List<ServerPermission>> serverAuthResult =
            ServerAuthService.Authorize(new ServerAuthContext(user, server));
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
            servers: [server.Id]
        ).Value;
        var result = ServerAuthService.Authorize(new ServerAuthContext(user, server));
        Assert.True(result.IsSuccess);
    }
}