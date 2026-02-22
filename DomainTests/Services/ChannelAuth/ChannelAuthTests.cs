using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Repositories;
using Domain.Services.ChannelAuth;
using Domain.Services.ServerAuthService;
using Domain.Utils;
using Moq;

public class ChannelAuthTests
{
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
        var serverRepository = new Mock<IServerRepository>();
        serverRepository
            .Setup(x => x.GetById(serverId))
            .Returns(() => server);

        Result<List<ChannelPermission>> channelAuthResult = new ChannelAuthService(
            new ServerAuthService(),
            serverRepository.Object
        ).Authorize(channel, user);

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
        var serverRepository = new Mock<IServerRepository>();
        serverRepository
            .Setup(x => x.GetById(serverId))
            .Returns(() => server);

        Result<List<ChannelPermission>> authResult = new ChannelAuthService(
            new ServerAuthService(),
            serverRepository.Object
        ).Authorize(channel, user);

        Assert.True(authResult.IsSuccess);
        Assert.Contains(ChannelPermission.SendingMessages, authResult.Value);
    }
}