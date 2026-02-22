using Domain;
using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.VoiceChat;
using Domain.Repositories;
using Domain.Services;
using Domain.Services.VoiceChatConnectionService;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Test.Domain.Services.Voice;

public class VoiceChannelConnectionTests
{
    public VoiceChannelConnectionTests()
    {
        DomainEventPublisher.Init(new ServiceCollection().BuildServiceProvider());
    }

    [Fact]
    public void VoiceChatConnectSuccess()
    {
        IVoiceChat chat = VoiceChannel.Create(
            new VoiceChannelId(Guid.NewGuid()),
            "voiceChannelName",
            new ServerId(Guid.NewGuid())
        ).Value;
        Client client = Client.Create(
            new ClientId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            null).Value;

        var voiceChatRepository = new Mock<IVoiceChatRepository>();
        voiceChatRepository.Setup(x => x.GetById(
            chat.Id
        )).Returns(
            chat
        );
        var clientRepository = new Mock<IClientRepository>();
        clientRepository.Setup(x => x.GetById(
            client.Id
        )).Returns(
            client
        );

        new VoiceChatConnectionService(
            clientRepository.Object,
            voiceChatRepository.Object
        ).Connect(chat, client);
        Assert.Contains(client.Id, chat.Clients.Select(x => x.ClientId).ToList());
        Assert.Equal(chat.Id, client.VoiceChatId);
    }

    [Fact]
    public void VoiceChatDisconnectSuccess()
    {
        var oldChatId = new VoiceChannelId(Guid.NewGuid());
        Client client = Client.Create(
            new ClientId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            oldChatId).Value;

        IVoiceChat oldChat = VoiceChannel.Create(
            oldChatId,
            "voiceChannel1",
            new ServerId(Guid.NewGuid())
        ).Value;
        oldChat.Connect(client);
        IVoiceChat chat = VoiceChannel.Create(
            new VoiceChannelId(Guid.NewGuid()),
            "voiceChannel1",
            new ServerId(Guid.NewGuid())
        ).Value;

        var voiceChatRepository = new Mock<IVoiceChatRepository>();
        voiceChatRepository.Setup(x => x.GetById(
            chat.Id
        )).Returns(
            chat
        );
        voiceChatRepository.Setup(x => x.GetById(
            oldChat.Id
        )).Returns(
            oldChat
        );

        var clientRepository = new Mock<IClientRepository>();
        clientRepository.Setup(x => x.GetById(
            client.Id
        )).Returns(
            client
        );

        new VoiceChatConnectionService(
            clientRepository.Object,
            voiceChatRepository.Object
        ).Connect(chat, client);

        Assert.DoesNotContain(client.Id, oldChat.Clients.Select(x => x.ClientId).ToList());
        Assert.Contains(client.Id, chat.Clients.Select(x => x.ClientId).ToList());
        Assert.Equal(chat.Id, client.VoiceChatId);
    }

    [Fact]
    public void VoiceChatConnectToAnotherChatSuccess()
    {
        var oldClientId = new ClientId(Guid.NewGuid());
        var userId = new UserId(Guid.NewGuid());
        var chatId = new VoiceChannelId(Guid.NewGuid());
        Client oldClient = Client.Create(
            oldClientId,
            userId,
            chatId).Value;
        Client client = Client.Create(
            new ClientId(Guid.NewGuid()),
            userId,
            null).Value;

        IVoiceChat chat = VoiceChannel.Create(
            chatId,
            "voiceChannelName",
            new ServerId(Guid.NewGuid())
        ).Value;
        chat.Connect(oldClient);

        var voiceChatRepository = new Mock<IVoiceChatRepository>();
        voiceChatRepository.Setup(x => x.GetById(
            chat.Id
        )).Returns(
            chat
        );

        var clientRepository = new Mock<IClientRepository>();
        clientRepository.Setup(x => x.GetById(
            client.Id
        )).Returns(
            client
        );

        clientRepository.Setup(x => x.GetById(
            oldClient.Id
        )).Returns(
            oldClient
        );

        new VoiceChatConnectionService(
            clientRepository.Object,
            voiceChatRepository.Object
        ).Connect(chat, client);
        Assert.DoesNotContain(oldClient.Id, chat.Clients.Select(x => x.ClientId).ToList());
        Assert.Contains(client.Id, chat.Clients.Select(x => x.ClientId).ToList());
        Assert.Equal(chat.Id, client.VoiceChatId);
        Assert.Null(oldClient.VoiceChatId);
    }
}