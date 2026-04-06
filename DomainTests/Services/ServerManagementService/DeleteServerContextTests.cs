using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Services.ServerManagement;

namespace DomainTests.Services.ServerManagementService;

public class DeleteServerContextTests
{
    [Fact]
    public void DeleteServerContextThrowsWhenVoiceHasClientsButActiveListEmpty()
    {
        ServerId sid = new ServerId(Guid.NewGuid());
        VoiceChannelId vid = new VoiceChannelId(Guid.NewGuid());
        UserId uid = new UserId(Guid.NewGuid());
        Client client = Client.Create(new ClientId(Guid.NewGuid()), uid, vid).Value;
        VoiceChannel voice = VoiceChannel.Create(vid, "vc", sid, activeClients: [client]).Value;
        Server server = Server.Create(sid, uid, "s", voiceChannels: [voice.Id]).Value;
        var ex = Assert.Throws<ArgumentException>(() =>
            new DeleteServerContext(server, [voice], [], []));
        Assert.Contains("активных клиентов", ex.Message);
    }

    [Fact]
    public void DeleteServerContextThrowsWhenSameClientInTwoVoiceChannels()
    {
        ServerId sid = new ServerId(Guid.NewGuid());
        UserId uid = new UserId(Guid.NewGuid());
        ClientId cid = new ClientId(Guid.NewGuid());
        Client c = Client.Create(cid, uid, new VoiceChannelId(Guid.NewGuid())).Value;
        VoiceChannel v1 = VoiceChannel.Create(new VoiceChannelId(Guid.NewGuid()), "a", sid, activeClients: [c]).Value;
        VoiceChannel v2 = VoiceChannel.Create(new VoiceChannelId(Guid.NewGuid()), "b", sid, activeClients: [c]).Value;
        Server server = Server.Create(sid, uid, "s", voiceChannels: [v1.Id, v2.Id]).Value;
        Assert.Throws<ArgumentException>(() =>
            new DeleteServerContext(server, [v1, v2], [],
                [c, c]));
    }

    [Fact]
    public void DeleteServerContextSucceedsWhenMultipleActiveClientsMatchVoiceState()
    {
        ServerId sid = new ServerId(Guid.NewGuid());
        VoiceChannelId vid = new VoiceChannelId(Guid.NewGuid());
        UserId u1 = new UserId(Guid.NewGuid());
        UserId u2 = new UserId(Guid.NewGuid());
        Client c1 = Client.Create(new ClientId(Guid.NewGuid()), u1, vid).Value;
        Client c2 = Client.Create(new ClientId(Guid.NewGuid()), u2, vid).Value;
        VoiceChannel voice = VoiceChannel.Create(vid, "vc", sid, activeClients: [c1, c2]).Value;
        Server server = Server.Create(sid, u1, "s", voiceChannels: [voice.Id]).Value;
        DeleteServerContext ctx = new DeleteServerContext(server, [voice], [], [c1, c2]);
        Assert.Equal(2, ctx.ActiveClients.Count);
    }

    [Fact]
    public void DeleteServerContextThrowsWhenActiveClientIdMissingFromListButCountMatches()
    {
        ServerId sid = new ServerId(Guid.NewGuid());
        VoiceChannelId vid = new VoiceChannelId(Guid.NewGuid());
        UserId uid = new UserId(Guid.NewGuid());
        Client inVoice = Client.Create(new ClientId(Guid.NewGuid()), uid, vid).Value;
        Client inList = Client.Create(new ClientId(Guid.NewGuid()), uid, vid).Value;
        VoiceChannel voice = VoiceChannel.Create(vid, "vc", sid, activeClients: [inVoice]).Value;
        Server server = Server.Create(sid, uid, "s", voiceChannels: [voice.Id]).Value;
        ArgumentException ex = Assert.Throws<ArgumentException>(() =>
            new DeleteServerContext(server, [voice], [], [inList]));
        Assert.Contains("которого нет в списке активных клиентов", ex.Message);
        Assert.Equal("activeClients", ex.ParamName);
    }

    [Fact]
    public void DeleteServerContextThrowsWhenActiveClientUserIdDoesNotMatchVoiceChatClient()
    {
        ServerId sid = new ServerId(Guid.NewGuid());
        VoiceChannelId vid = new VoiceChannelId(Guid.NewGuid());
        ClientId cid = new ClientId(Guid.NewGuid());
        UserId userInVoice = new UserId(Guid.NewGuid());
        UserId userInList = new UserId(Guid.NewGuid());
        Client forVoice = Client.Create(cid, userInVoice, vid).Value;
        Client inList = Client.Create(cid, userInList, vid).Value;
        VoiceChannel voice = VoiceChannel.Create(vid, "vc", sid, activeClients: [forVoice]).Value;
        Server server = Server.Create(sid, userInVoice, "s", voiceChannels: [voice.Id]).Value;
        ArgumentException ex = Assert.Throws<ArgumentException>(() =>
            new DeleteServerContext(server, [voice], [], [inList]));
        Assert.Contains("UserId в списке активных клиентов не совпадает", ex.Message);
        Assert.Equal("activeClients", ex.ParamName);
    }

    [Fact]
    public void DeleteServerContextThrowsWhenActiveClientVoiceChatIdIsNull()
    {
        ServerId sid = new ServerId(Guid.NewGuid());
        VoiceChannelId vid = new VoiceChannelId(Guid.NewGuid());
        UserId uid = new UserId(Guid.NewGuid());
        ClientId cid = new ClientId(Guid.NewGuid());
        Client inVoice = Client.Create(cid, uid, vid).Value;
        Client inList = Client.Create(cid, uid, null).Value;
        VoiceChannel voice = VoiceChannel.Create(vid, "vc", sid, activeClients: [inVoice]).Value;
        Server server = Server.Create(sid, uid, "s", voiceChannels: [voice.Id]).Value;
        ArgumentException ex = Assert.Throws<ArgumentException>(() =>
            new DeleteServerContext(server, [voice], [], [inList]));
        Assert.Contains("VoiceChatId должен быть задан", ex.Message);
        Assert.Equal("activeClients", ex.ParamName);
    }

    [Fact]
    public void DeleteServerContextThrowsWhenActiveClientVoiceChatIdDoesNotMatchChannel()
    {
        ServerId sid = new ServerId(Guid.NewGuid());
        VoiceChannelId channelId = new VoiceChannelId(Guid.NewGuid());
        VoiceChannelId otherChannelId = new VoiceChannelId(Guid.NewGuid());
        UserId uid = new UserId(Guid.NewGuid());
        ClientId cid = new ClientId(Guid.NewGuid());
        Client inVoice = Client.Create(cid, uid, channelId).Value;
        Client inList = Client.Create(cid, uid, otherChannelId).Value;
        VoiceChannel voice = VoiceChannel.Create(channelId, "vc", sid, activeClients: [inVoice]).Value;
        Server server = Server.Create(sid, uid, "s", voiceChannels: [voice.Id]).Value;
        ArgumentException ex = Assert.Throws<ArgumentException>(() =>
            new DeleteServerContext(server, [voice], [], [inList]));
        Assert.Contains("VoiceChatId не совпадает с голосовым каналом", ex.Message);
        Assert.Equal("activeClients", ex.ParamName);
    }
}