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
    public void ConnectConnectsNewClient()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        VoiceChannelId channelId = new VoiceChannelId(Guid.NewGuid());
        UserId userId = new UserId(Guid.NewGuid());
        VoiceChannel voiceChannel =
            VoiceChannel.Create(channelId, "vc", serverId, activeClients: []).Value;
        Client newClient = Client.Create(new ClientId(Guid.NewGuid()), userId, null).Value;
        VoiceChatConnectionContext ctx = new VoiceChatConnectionContext(voiceChannel, newClient);
        Result result = VoiceChatConnectionService.Connect(ctx);
        Assert.True(result.IsSuccess);
        Assert.NotNull(newClient.VoiceChatId);
        Assert.Equal(channelId.Value, newClient.VoiceChatId!.Value);
        Assert.Contains(newClient.Id, voiceChannel.Clients.Select(c => c.ClientId));
        Sink.Verify(
            s => s.Enqueue(It.Is<VoiceChatConnectionStateEvent>(e =>
                e.ClientId.Equals(newClient.Id)
                && e.ConnectionState == VoiceChatConnectionState.Connected)),
            Times.Once);
    }
}