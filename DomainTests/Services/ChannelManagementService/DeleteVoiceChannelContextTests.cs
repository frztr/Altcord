using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Services.ChannelManagement;

namespace DomainTests.Services.ChannelManagementService;

public class DeleteVoiceChannelContextTests
{
    [Fact]
    public void DeleteVoiceChannelContextThrowsWhenChannelNotOnServer()
    {
        ServerId sid = new ServerId(Guid.NewGuid());
        User user = User.Create(new UserId(Guid.NewGuid()), "u", servers: [sid]).Value;
        Server server = Server.Create(sid, user.Id, "s").Value;
        VoiceChannel voiceChannel = VoiceChannel.Create(
            new VoiceChannelId(Guid.NewGuid()), "vc", sid).Value;
        Assert.Throws<ArgumentException>(() =>
            new DeleteVoiceChannelContext(server, voiceChannel, user, []));
    }
    
    [Fact]
    public void DeleteVoiceChannelContextThrowsWhenActiveClientCountDoesNotMatchVoiceChannel()
    {
        ServerId sid = new ServerId(Guid.NewGuid());
        VoiceChannelId vid = new VoiceChannelId(Guid.NewGuid());
        UserId uid = new UserId(Guid.NewGuid());
        User user = User.Create(new UserId(Guid.NewGuid()), "u", servers: [sid]).Value;
        Client inChannel = Client.Create(new ClientId(Guid.NewGuid()), uid, vid).Value;
        VoiceChannel channel = VoiceChannel.Create(vid, "vc", sid, activeClients: [inChannel]).Value;
        Server server = Server.Create(sid, user.Id, "s", voiceChannels: [channel.Id]).Value;
        ArgumentException ex = Assert.Throws<ArgumentException>(() =>
            new DeleteVoiceChannelContext(server, channel, user, []));
        Assert.Equal(
            "Число активных клиентов (0) не совпадает с числом в голосовом канале (1).",
            ex.Message);
    }
}