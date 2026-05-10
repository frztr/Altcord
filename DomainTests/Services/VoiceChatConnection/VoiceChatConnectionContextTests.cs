using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Services.VoiceChatConnection;

namespace DomainTests.Services.VoiceChatConnection;

public class VoiceChatConnectionContextTests
{
    [Fact]
    public void ConstructorSucceeds()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        VoiceChannelId channelId = new VoiceChannelId(Guid.NewGuid());
        VoiceChannel voiceChannel = VoiceChannel.Create(channelId, "vc", serverId).Value;
        User user = User.Create(new UserId(Guid.NewGuid()), "user", servers: [serverId]).Value;
        Client client = Client.Create(new ClientId(Guid.NewGuid()), user.Id, null).Value;
        VoiceChatConnectionContext ctx = new VoiceChatConnectionContext(voiceChannel, client);
        Assert.Same(voiceChannel, ctx.VoiceChat);
        Assert.Same(client, ctx.Client);
    }
}