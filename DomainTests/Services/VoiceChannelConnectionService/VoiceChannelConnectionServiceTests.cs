using Domain;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Repositories;
using Domain.Services.ChannelAuth;
using Domain.Services.ServerAuth;
using Domain.Services.VoiceChannelConnection;
using Domain.Services.VoiceChatConnectionService;
using Domain.Utils;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

namespace DomainTests.Services.VoiceChannelConnectionService;

public class VoiceChannelConnectionServiceTests : TestBedWithDI<TestFixture>
{
    [Inject] private Mock<IUserRepository> UserRepository { get; set; } = null!;

    [Inject] private Mock<IClientRepository> ClientRepository { get; set; } = null!;

    [Inject] private Mock<IServerRepository> ServerRepository { get; set; } = null!;

    public VoiceChannelConnectionServiceTests(ITestOutputHelper testOutputHelper, TestFixture fixture) : base(
        testOutputHelper, fixture)
    {
        DomainEventPublisher.Init(
            new ServiceCollection()
                .BuildServiceProvider()
        );
    }

    [Fact]
    public void VoiceChannelConnectDisconnectSuccess()
    {
        var serverId = new ServerId(Guid.NewGuid());

        VoiceChannel voiceChannel = VoiceChannel.Create(
            new VoiceChannelId(Guid.NewGuid()),
            "voiceChannelName",
            serverId
        ).Value;

        Server server = Server.Create(
            serverId,
            new UserId(Guid.NewGuid()),
            "username",
            voiceChannels: [voiceChannel.Id]
        ).Value;

        var user = User.Create(
            new UserId(Guid.NewGuid()),
            "username",
            servers: [server.Id]
        ).Value;

        Client client = Client.Create(
            new ClientId(Guid.NewGuid()),
            user.Id
        ).Value;


        UserRepository
            .Setup(x => x.GetById(user.Id))
            .Returns(() => user);

        ServerRepository
            .Setup(x => x.GetById(server.Id))
            .Returns(() => server);

        ClientRepository
            .Setup(x => x.GetById(client.Id))
            .Returns(() => client);

        var voiceChannelConnectionService = new Domain.Services.VoiceChannelConnection.VoiceChannelConnectionService(
            UserRepository.Object,
            new ChannelAuthService(
                new ServerAuthService(),
                ServerRepository.Object
            ),
            new VoiceChatConnectionService()
        );

        Result connectResult =
            voiceChannelConnectionService.Connect(new VoiceChannelConnectionContext(voiceChannel, client));
        Assert.True(connectResult.IsSuccess);

        Result disconnectResult =
            voiceChannelConnectionService.Disconnect(new VoiceChannelDisconnectionContext(voiceChannel, client));
        Assert.True(disconnectResult.IsSuccess);
    }
}