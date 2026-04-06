using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Repositories;
using Domain.Services.VoiceChannelConnection;
using Domain.Utils;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

namespace DomainTests.Services.VoiceChannelConnection;

public class VoiceChannelConnectionTests(ITestOutputHelper testOutputHelper, TestFixture fixture)
    : TestBedWithDI<TestFixture>(testOutputHelper,
        fixture)
{
    [Inject] private Mock<IClientRepository> ClientRepository { get; set; } = null!;

    [Inject] private Domain.Services.VoiceChannelConnection.VoiceChannelConnectionService VoiceChannelConnectionService { get; set; } = null!;

    [Inject] private Mock<IUserRepository> UserRepository { get; set; } = null!;

    [Inject] private Mock<IServerRepository> ServerRepository { get; set; } = null!;

    [Fact]
    public void VoiceChannelConnectSuccess()
    {
        UserId userId = new UserId(Guid.NewGuid());
        VoiceChannelId voiceChannelId = new VoiceChannelId(Guid.NewGuid());

        Server server = Server.Create(new ServerId(Guid.NewGuid()), userId, "serverName").Value;

        User user = User.Create(
            userId, "username", "", servers: [server.Id]
        ).Value;

        VoiceChannel chat = VoiceChannel.Create(
            voiceChannelId,
            "voiceChannelName",
            server.Id
        ).Value;
        Client client = Client.Create(
            new ClientId(Guid.NewGuid()),
            userId,
            null).Value;

        UserRepository.Setup(x => x.GetById(userId))
            .Returns(user);
        
        ClientRepository.Setup(x => x.GetById(
            client.Id
        )).Returns(
            client
        );

        ServerRepository.Setup(x => x.GetById(server.Id))
            .Returns(server);

        Result result = VoiceChannelConnectionService.Connect(new VoiceChannelConnectionContext(server, chat, client));
        Assert.True(result.IsSuccess);
        Assert.Contains(client.Id, chat.Clients.Select(x => x.ClientId).ToList());
        Assert.Equal(chat.Id, client.VoiceChatId);
    }

    [Fact]
    public void VoiceChannelDisconnectSuccess()
    {
        UserId userId = new UserId(Guid.NewGuid());
        VoiceChannelId voiceChannelId = new VoiceChannelId(Guid.NewGuid());

        Server server = Server.Create(new ServerId(Guid.NewGuid()), userId, "serverName").Value;

        User user = User.Create(
            userId, "username", "", servers: [server.Id]
        ).Value;

        Client client = Client.Create(
            new ClientId(Guid.NewGuid()),
            user.Id,
            null).Value;

        VoiceChannel chat = VoiceChannel.Create(
            voiceChannelId,
            "voiceChannel1",
            server.Id
        ).Value;
        chat.Connect(client);

        UserRepository.Setup(x => x.GetById(userId))
            .Returns(user);

        ClientRepository.Setup(x => x.GetById(
            client.Id
        )).Returns(
            client
        );

        ServerRepository.Setup(x => x.GetById(server.Id))
            .Returns(server);

        VoiceChannelConnectionService.Disconnect(new VoiceChannelDisconnectionContext(server, chat, client));

        Assert.DoesNotContain(client.Id, chat.Clients.Select(x => x.ClientId).ToList());
        Assert.Null(client.VoiceChatId);
    }
}