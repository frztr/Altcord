using Domain;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Events.VoiceChannel;
using Domain.Services.VoiceChatConnection;
using Domain.Utils;
using Moq;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

namespace DomainTests.Services.VoiceChatConnection;

public class VoiceChatConnectionServiceTests(ITestOutputHelper testOutputHelper, TestFixture fixture)
    : TestBedWithDI<TestFixture>(testOutputHelper, fixture)
{
    [Inject] private VoiceChatConnectionService VoiceChatConnectionService { get; set; } = null!;

    [Inject] private Mock<IDomainEventSink> Sink { get; set; } = null!;

    [Fact]
    public void ConnectDisconnectsOldClientThenConnectsNewClientSameUser()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        VoiceChannelId channelId = new VoiceChannelId(Guid.NewGuid());
        UserId userId = new UserId(Guid.NewGuid());
        Client oldClient = Client.Create(new ClientId(Guid.NewGuid()), userId, channelId).Value;
        VoiceChannel voiceChannel =
            VoiceChannel.Create(channelId, "vc", serverId, activeClients: [oldClient]).Value;
        Client newClient = Client.Create(new ClientId(Guid.NewGuid()), userId, null).Value;
        VoiceChatConnectionContext ctx = new VoiceChatConnectionContext(voiceChannel, newClient, oldClient);
        Result result = VoiceChatConnectionService.Connect(ctx);
        Assert.True(result.IsSuccess);
        Assert.Null(oldClient.VoiceChatId);
        Assert.NotNull(newClient.VoiceChatId);
        Assert.Equal(channelId.Value, newClient.VoiceChatId!.Value);
        Assert.DoesNotContain(oldClient.Id, voiceChannel.Clients.Select(c => c.ClientId));
        Assert.Contains(newClient.Id, voiceChannel.Clients.Select(c => c.ClientId));
        Sink.Verify(
            s => s.Enqueue(It.Is<VoiceChatConnectionStateEvent>(e =>
                e.ClientId.Equals(oldClient.Id)
                && e.ConnectionState == VoiceChatConnectionState.DISCONNECTED)),
            Times.Once);
        Sink.Verify(
            s => s.Enqueue(It.Is<VoiceChatConnectionStateEvent>(e =>
                e.ClientId.Equals(newClient.Id)
                && e.ConnectionState == VoiceChatConnectionState.CONNECTED)),
            Times.Once);
    }
}