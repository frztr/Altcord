using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Services.VoiceChatConnection;

namespace DomainTests.Services.VoiceChatConnection;

public class VoiceChatConnectionContextTests
{
    [Fact]
    public void ConstructorSucceedsWhenOldClientIsNull()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        VoiceChannelId channelId = new VoiceChannelId(Guid.NewGuid());
        VoiceChannel voiceChannel = VoiceChannel.Create(channelId, "vc", serverId).Value;
        User user = User.Create(new UserId(Guid.NewGuid()), "user", servers: [serverId]).Value;
        Client client = Client.Create(new ClientId(Guid.NewGuid()), user.Id, null).Value;
        VoiceChatConnectionContext ctx = new VoiceChatConnectionContext(voiceChannel, client, null);
        Assert.Same(voiceChannel, ctx.VoiceChat);
        Assert.Same(client, ctx.Client);
        Assert.Null(ctx.OldClient);
    }

    [Fact]
    public void ConstructorThrowsWhenOldClientHasDifferentUserId()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        VoiceChannelId channelId = new VoiceChannelId(Guid.NewGuid());
        VoiceChannel voiceChannel = VoiceChannel.Create(channelId, "vc", serverId).Value;
        UserId userA = new UserId(Guid.NewGuid());
        UserId userB = new UserId(Guid.NewGuid());
        Client client = Client.Create(new ClientId(Guid.NewGuid()), userA, null).Value;
        Client oldClient = Client.Create(new ClientId(Guid.NewGuid()), userB, channelId).Value;
        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
            new VoiceChatConnectionContext(voiceChannel, client, oldClient));
        Assert.Equal("OldClient.UserId not equal to Client.UserId", ex.Message);
    }

    [Fact]
    public void ConstructorThrowsWhenOldClientVoiceChatIdDoesNotMatchVoiceChat()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        VoiceChannelId targetChannelId = new VoiceChannelId(Guid.NewGuid());
        VoiceChannelId otherChannelId = new VoiceChannelId(Guid.NewGuid());
        VoiceChannel voiceChannel = VoiceChannel.Create(targetChannelId, "target", serverId).Value;
        UserId userId = new UserId(Guid.NewGuid());
        Client oldClient = Client.Create(new ClientId(Guid.NewGuid()), userId, otherChannelId).Value;
        Client client = Client.Create(new ClientId(Guid.NewGuid()), userId, null).Value;
        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
            new VoiceChatConnectionContext(voiceChannel, client, oldClient));
        Assert.Equal("OldClient.VoiceChatId not equal VoiceChat.Id", ex.Message);
    }
}