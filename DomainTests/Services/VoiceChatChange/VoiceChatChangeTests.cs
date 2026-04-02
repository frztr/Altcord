using Domain.Aggregates.Client;
using Domain.Aggregates.Group;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Repositories;
using Domain.Services.VoiceConnection;
using Domain.Utils;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;


namespace DomainTests.Services.VoiceChatChange;

public class VoiceChatChangeTests(ITestOutputHelper testOutputHelper, TestFixture fixture)
    : TestBedWithDI<TestFixture>(testOutputHelper, fixture)
{
    [Inject] private VoiceConnectionService VoiceConnectionService { get; set; } = null!;

    [Inject] private Mock<IUserRepository> UserRepository { get; set; } = null!;
    [Inject] private Mock<IServerRepository> ServerRepository { get; set; } = null!;

    [Fact]
    public void JoinGroupAndLeaveFromChannel()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        ClientId clientId = new ClientId(Guid.NewGuid());
        VoiceChannelId voiceChannelId = new VoiceChannelId(Guid.NewGuid());

        User user = User.Create(new UserId(Guid.NewGuid()), "username", servers: [serverId])
            .Value;

        UserRepository.Setup(r => r.GetById(user.Id))
            .Returns(user);

        Client client = Client.Create(clientId, user.Id, voiceChannelId).Value;

        VoiceChannel voiceChannel =
            VoiceChannel.Create(voiceChannelId, "voiceChannel", serverId,
                activeClients: [client]).Value;

        Server server = Server.Create(serverId, user.Id, "serverName", new List<TextChannelId>(),
            [voiceChannel.Id]).Value;

        ServerRepository.Setup(r => r.GetById(server.Id))
            .Returns(server);

        Group group = Group.Create(
            new GroupId(Guid.NewGuid()),
            [user.Id], null).Value;

        VoiceConnection targetConnection = new VoiceConnection(null, group);
        VoiceConnection previousConnection = new VoiceConnection(voiceChannel, null);
        VoiceConnectionContext ctx = new VoiceConnectionContext(client, targetConnection, previousConnection,
            null);


        Result connectionResult =
            VoiceConnectionService.Connect(ctx);
        Assert.True(connectionResult.IsSuccess);
        Assert.DoesNotContain(client.Id, voiceChannel.Clients.Select(x => x.ClientId).ToList());
        Assert.NotNull(ctx.TargetConnection.VoiceChat);
        Assert.NotNull(group.ActiveCallId);
        Assert.Contains(client.Id, (ctx.TargetConnection.VoiceChat).Clients.Select(x => x.ClientId).ToList());
    }
}