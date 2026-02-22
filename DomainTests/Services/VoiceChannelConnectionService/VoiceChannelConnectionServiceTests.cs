using Domain;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Repositories;
using Domain.Services;
using Domain.Services.ChannelAuth;
using Domain.Services.ServerAuthService;
using Domain.Services.VoiceChannelConnectionService;
using Domain.Services.VoiceChatConnectionService;
using Domain.Utils;
using Microsoft.Extensions.DependencyInjection;
using Moq;

public class VoiceChannelConnectionServiceTests
{
    public VoiceChannelConnectionServiceTests()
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

        var userRepo = new Mock<IUserRepository>();
        var serverRepo = new Mock<IServerRepository>();
        var clientRepo = new Mock<IClientRepository>();
        var voiceChatRepo = new Mock<IVoiceChatRepository>();

        userRepo
            .Setup(x => x.GetById(user.Id))
            .Returns(() => user);

        serverRepo
            .Setup(x => x.GetById(server.Id))
            .Returns(() => server);

        clientRepo
            .Setup(x => x.GetById(client.Id))
            .Returns(() => client);

        voiceChatRepo
            .Setup(x => x.GetById(voiceChannel.Id))
            .Returns(() => voiceChannel);

        var voiceChannelConnectionService = new VoiceChannelConnectionService(
            userRepo.Object,
            new ChannelAuthService(
                new ServerAuthService(),
                serverRepo.Object
            ),
            new VoiceChatConnectionService(
                clientRepo.Object,
                voiceChatRepo.Object
            )
        );

        Result connectResult = voiceChannelConnectionService.Connect(
            voiceChannel,
            client
        );
        Assert.True(connectResult.IsSuccess);

        Result disconnectResult = voiceChannelConnectionService.Disconnect(
            voiceChannel,
            client
        );
        Assert.True(disconnectResult.IsSuccess);
    }
}