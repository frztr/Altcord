using Domain;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Services.ServerAuth;
using Domain.Utils;
using DomainTests;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

public class ServerAuthServiceTests : TestBedWithDI<TestFixture>
{
    [Inject] public ServerAuthService ServerAuthService { get; set; } = null!;
    
    public ServerAuthServiceTests(ITestOutputHelper testOutputHelper, TestFixture fixture) : base(testOutputHelper, fixture)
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
        Result<List<ServerPermission>> serverAuthResult = ServerAuthService.Authorize(server, user);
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
        var result = ServerAuthService.Authorize(server, user);
        Assert.True(result.IsSuccess);
    }
}