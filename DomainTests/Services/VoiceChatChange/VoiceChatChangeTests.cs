using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.Group;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.VoiceChat;
using Domain.Repositories;
using Domain.Services.RoomCalling;
using Domain.Services.VoiceConnection;
using Domain.Utils;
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

    [Inject] private RoomCallingService RoomCallingService { get; set; } = null!;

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

        IVoiceConnection targetConnection = new RoomVoiceConnection(group, null, null);
        IVoiceConnection previousConnection = new VoiceChannelVoiceConnection(server, voiceChannel);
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

    [Fact]
    public void LeaveCallAndJoinVoiceChannel()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        VoiceChannelId voiceChannelId = new VoiceChannelId(Guid.NewGuid());
        User user = User.Create(
            new UserId(Guid.NewGuid()),
            "username",
            servers: [serverId]
        ).Value;
        UserRepository
            .Setup(r => r.GetById(user.Id))
            .Returns(user);
        VoiceChannel voiceChannel = VoiceChannel.Create(
            voiceChannelId,
            "voiceChannel",
            serverId
        ).Value;
        Server server = Server.Create(
            serverId,
            user.Id,
            "serverName",
            new List<TextChannelId>(),
            [voiceChannel.Id]
        ).Value;
        ServerRepository
            .Setup(r => r.GetById(server.Id))
            .Returns(server);
        Group group = Group.Create(
            new GroupId(Guid.NewGuid()),
            [user.Id],
            null
        ).Value;
        Client client = Client.Create(new ClientId(Guid.NewGuid()), user.Id, null).Value;
        RoomConnectionContext roomCtx = new RoomConnectionContext(group, null, client);
        Result joinCallResult = RoomCallingService.JoinCall(roomCtx);
        Assert.True(joinCallResult.IsSuccess);
        Assert.NotNull(roomCtx.ActiveCall);
        Call activeCall = roomCtx.ActiveCall;
        Assert.Contains(
            client.Id,
            ((IVoiceChat)activeCall).Clients.Select(c => c.ClientId));
        IVoiceConnection previousConnection = new RoomVoiceConnection(group, activeCall, null);
        IVoiceConnection targetConnection = new VoiceChannelVoiceConnection(server, voiceChannel);
        VoiceConnectionContext ctx = new VoiceConnectionContext(
            client,
            targetConnection,
            previousConnection,
            null);
        Result connectionResult = VoiceConnectionService.Connect(ctx);
        Assert.True(connectionResult.IsSuccess);
        Assert.Empty(((IVoiceChat)activeCall).Clients);
        Assert.Equal(CallStatus.Ended, activeCall.CallStatus);
        Assert.Null(group.ActiveCallId);
        Assert.NotNull(client.VoiceChatId);
        Assert.Equal(voiceChannelId.Value, client.VoiceChatId.Value);
        Assert.Contains(client.Id, voiceChannel.Clients.Select(x => x.ClientId));
    }
}