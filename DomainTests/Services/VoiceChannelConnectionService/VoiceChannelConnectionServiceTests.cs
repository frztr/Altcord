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
using DomainTests;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

public class VoiceChannelConnectionServiceTests : TestBedWithDI<TestFixture>
{
    [Inject] public Mock<IUserRepository> UserRepository { get; set; }

    [Inject] public Mock<IClientRepository> ClientRepository { get; set; }

    [Inject] public Mock<IServerRepository> ServerRepository { get; set; }

    [Inject] public Mock<IVoiceChatRepository> VoiceChatRepository { get; set; }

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
            voiceChannels: new List<VoiceChannelId>() { voiceChannel.Id }
        ).Value;

        var user = User.Create(
            new UserId(Guid.NewGuid()),
            "username",
            servers: new List<ServerId>() { server.Id }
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

        VoiceChatRepository
            .Setup(x => x.GetById(voiceChannel.Id))
            .Returns(() => voiceChannel);

        var voiceChannelConnectionService = new VoiceChannelConnectionService(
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