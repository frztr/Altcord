using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Repositories;
using Domain.Services.ChannelAuth;
using Domain.Utils;
using Moq;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

namespace DomainTests.Services.ChannelAuth;

public class ChannelAuthTests(ITestOutputHelper testOutputHelper, TestFixture fixture)
    : TestBedWithDI<TestFixture>(testOutputHelper, fixture)
{
    [Inject] private ChannelAuthService ChannelAuthService { get; set; } = null!;

    [Inject] private Mock<IServerRepository> ServerRepository { get; set; } = null!;

    [Fact]
    public void ChannelRequestAccessFailNotChannelMember()
    {
        var serverId = new ServerId(Guid.NewGuid());
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username",
            servers: [serverId]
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

        Result<List<ChannelPermission>> channelAuthResult =
            ChannelAuthService.Authorize(new ChannelAuthContext(user, server, channel));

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
            servers: [serverId]
        ).Value;
        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "TextChannel",
            serverId,
            true,
            allowedUsers: [user.Id]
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

        Result<List<ChannelPermission>> authResult =
            ChannelAuthService.Authorize(new ChannelAuthContext(user, server, channel));

        Assert.True(authResult.IsSuccess);
        Assert.Contains(ChannelPermission.SENDING_MESSAGES, authResult.Value);
    }

    [Fact]
    public void ChannelRequestAccessOwnerGetsManagingMessagesPermission()
    {
        ServerId serverId = new(Guid.NewGuid());
        UserId ownerId = new(Guid.NewGuid());
        User owner = User.Create(
            ownerId,
            "owner",
            servers: [serverId]
        ).Value;
        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "private",
            serverId,
            isPrivate: true,
            allowedUsers: []
        ).Value;
        Server server = Server.Create(
            serverId,
            ownerId,
            "serverName"
        ).Value;
        Result<List<ChannelPermission>> authResult =
            ChannelAuthService.Authorize(new ChannelAuthContext(owner, server, channel));
        Assert.True(authResult.IsSuccess);
        Assert.Contains(ChannelPermission.SENDING_MESSAGES, authResult.Value);
        Assert.Contains(ChannelPermission.MANAGING_MESSAGES, authResult.Value);
    }

    [Fact]
    public void ChannelRequestAccessMemberGetsOnlySendingMessagesPermission()
    {
        ServerId serverId = new(Guid.NewGuid());
        UserId ownerId = new(Guid.NewGuid());
        UserId memberId = new(Guid.NewGuid());
        User member = User.Create(
            memberId,
            "member",
            servers: [serverId]
        ).Value;
        TextChannel channel = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "public",
            serverId,
            isPrivate: false
        ).Value;
        Server server = Server.Create(
            serverId,
            ownerId,
            "serverName"
        ).Value;
        Result<List<ChannelPermission>> authResult =
            ChannelAuthService.Authorize(new ChannelAuthContext(member, server, channel));
        Assert.True(authResult.IsSuccess);
        Assert.Contains(ChannelPermission.SENDING_MESSAGES, authResult.Value);
        Assert.DoesNotContain(ChannelPermission.MANAGING_MESSAGES, authResult.Value);
    }
}