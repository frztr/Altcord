using System.Runtime.InteropServices;
using Domain;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Repositories;
using Domain.Services.VoiceChannelConnection;
using Domain.Utils;
using DomainTests;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

namespace Test.Domain.Services.Voice;

public class VoiceChannelConnectionTests : TestBedWithDI<TestFixture>
{
    [Inject] public Mock<IVoiceChatRepository> VoiceChatRepository { get; set; } = null!;

    [Inject] public Mock<IClientRepository> ClientRepository { get; set; } = null!;

    [Inject] public VoiceChannelConnectionService VoiceChannelConnectionService { get; set; } = null!;

    [Inject] public Mock<IUserRepository> UserRepository { get; set; } = null!;

    [Inject] public Mock<IServerRepository> ServerRepository { get; set; } = null!;


    public VoiceChannelConnectionTests(ITestOutputHelper testOutputHelper, TestFixture fixture) : base(testOutputHelper,
        fixture)
    {
        DomainEventPublisher.Init(new ServiceCollection().BuildServiceProvider());
    }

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

        VoiceChatRepository.Setup(x => x.GetById(
            chat.Id
        )).Returns(
            chat
        );
        ClientRepository.Setup(x => x.GetById(
            client.Id
        )).Returns(
            client
        );

        ServerRepository.Setup(x => x.GetById(server.Id))
            .Returns(server);

        Result result = VoiceChannelConnectionService.Connect(new VoiceChannelConnectionContext(chat, client));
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

        VoiceChatRepository.Setup(x => x.GetById(
            chat.Id
        )).Returns(
            chat
        );

        ClientRepository.Setup(x => x.GetById(
            client.Id
        )).Returns(
            client
        );

        ServerRepository.Setup(x => x.GetById(server.Id))
            .Returns(server);

        VoiceChannelConnectionService.Disconnect(new VoiceChannelDisconnectionContext(chat, client));

        Assert.DoesNotContain(client.Id, chat.Clients.Select(x => x.ClientId).ToList());
        Assert.Null(client.VoiceChatId);
    }
}