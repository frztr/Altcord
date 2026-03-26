using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Repositories;
using Domain.Services.ChannelAuth;
using Domain.Utils;
using DomainTests;
using Moq;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

public class ChannelAuthTests : TestBedWithDI<TestFixture>
{
    [Inject] public ChannelAuthService ChannelAuthService { get; set; } = null!;

    [Inject] public Mock<IServerRepository> ServerRepository { get; set; } = null!;
    public ChannelAuthTests(ITestOutputHelper testOutputHelper, TestFixture fixture) : base(testOutputHelper, fixture)
    {
    }

    [Fact]
    public void ChannelRequestAccessFailNotChannelMember()
    {
        var serverId = new ServerId(Guid.NewGuid());
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username",
            servers: new List<ServerId>() { serverId }
        ).Value;
        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "TextChannel",
            serverId,
            true,
            allowedUsers: new List<UserId>() { }
        ).Value;
        Assert.True(channel.IsPrivate);

        Server server = Server.Create(
            serverId,
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;
        
        ServerRepository
            .Setup(x => x.GetById(serverId))
            .Returns(() => server);

        Result<List<ChannelPermission>> channelAuthResult = ChannelAuthService.Authorize(channel, user);

        Assert.True(channelAuthResult.IsFailure);
        Assert.Equal("Пользователь username не имеет доступа к данному каналу.", channelAuthResult.Error);
    }

    [Fact]
    public void ChannelRequestAccessSuccess()
    {
        var serverId = new ServerId(Guid.NewGuid());
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username",
            servers: new List<ServerId>() { serverId }
        ).Value;
        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "TextChannel",
            serverId,
            true,
            allowedUsers: new List<UserId>() { user.Id }
        ).Value;
        Assert.True(channel.IsPrivate);
        Assert.Contains(user.Id, channel.AllowedUsers);

        Server server = Server.Create(
            serverId,
            new UserId(Guid.NewGuid()),
            "serverName"
        ).Value;
        
        ServerRepository
            .Setup(x => x.GetById(serverId))
            .Returns(() => server);

        Result<List<ChannelPermission>> authResult = ChannelAuthService.Authorize(channel, user);

        Assert.True(authResult.IsSuccess);
        Assert.Contains(ChannelPermission.SENDING_MESSAGES, authResult.Value);
    }
}