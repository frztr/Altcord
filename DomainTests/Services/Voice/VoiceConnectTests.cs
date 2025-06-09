using System.Linq.Expressions;
using System.Text.Json.Nodes;
using Domain;
using Domain.Aggregates.ClientAggregate;
using Domain.Aggregates.UserAggregate;
using Domain.Aggregates.VoiceChatAggregate;
using Domain.Repositories;
using Domain.Services;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Test.Domain.Services.Voice;

public class VoiceChatTests
{
    public VoiceChatTests()
    {
        DomainEventPublisher.Init(new ServiceCollection().BuildServiceProvider());
    }

    [Fact]
    public void Test1()
    {
        VoiceChat chat = new VoiceChat(
            new VoiceChatId(Guid.NewGuid())
        );

        Client client = new Client(
            new ClientId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            null);

        Enumerable.Repeat(()=>
                new Client(
                new ClientId(Guid.NewGuid()),
                new UserId(Guid.NewGuid()),
                null),
        100).ToList().ForEach(genFunc => {
            var cl = genFunc();
            chat.Connect(cl);
        });
        
        var voiceChatRepository = new Mock<IVoiceChatRepository>();
        voiceChatRepository.Setup(x => x.getById(
            chat.Id
        )).Returns(
            chat
        );
        var clientRepository = new Mock<IClientRepository>();
        clientRepository.Setup(x => x.getById(
            client.Id
        )).Returns(
            client
        );
        Exception ex;
        ex = Assert.Throws<Exception>(() => new VoiceService(
            clientRepository.Object,
            voiceChatRepository.Object,
            null
        ).connect(chat, client));
        Assert.Equal("Клиентов голосового чата не может быть более 100.", ex.Message);
    }

    [Fact]
    public void Test2()
    {
        VoiceChat chat = new VoiceChat(
            new VoiceChatId(Guid.NewGuid())
        );
        Client client = new Client(
            new ClientId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            null);

        var voiceChatRepository = new Mock<IVoiceChatRepository>();
        voiceChatRepository.Setup(x => x.getById(
            chat.Id
        )).Returns(
            chat
        );
        var clientRepository = new Mock<IClientRepository>();
        clientRepository.Setup(x => x.getById(
            client.Id
        )).Returns(
            client
        );

        new VoiceService(
            clientRepository.Object,
            voiceChatRepository.Object,
            null
        ).connect(chat, client);
        Assert.Contains(client.Id, chat.Members.Select(x => x.ClientId).ToList());
        Assert.Equal(chat.Id, client.VoiceChatId);
    }

    [Fact]
    public void Test3()
    {
        var oldChatId = new VoiceChatId(Guid.NewGuid());
        Client client = new Client(
            new ClientId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            oldChatId);

        VoiceChat oldChat = new VoiceChat(
            oldChatId
        );
        oldChat.Connect(client);
        VoiceChat chat = new VoiceChat(
            new VoiceChatId(Guid.NewGuid())
        );

        var voiceChatRepository = new Mock<IVoiceChatRepository>();
        voiceChatRepository.Setup(x => x.getById(
            chat.Id
        )).Returns(
            chat
        );
        voiceChatRepository.Setup(x => x.getById(
            oldChat.Id
        )).Returns(
            oldChat
        );

        var clientRepository = new Mock<IClientRepository>();
        clientRepository.Setup(x => x.getById(
            client.Id
        )).Returns(
            client
        );

        new VoiceService(
            clientRepository.Object,
            voiceChatRepository.Object,
            null
        ).connect(chat, client);

        Assert.DoesNotContain(client.Id, oldChat.Members.Select(x => x.ClientId).ToList());
        Assert.Contains(client.Id, chat.Members.Select(x => x.ClientId).ToList());
        Assert.Equal(chat.Id, client.VoiceChatId);
    }

    [Fact]
    public void Test4()
    {
        var oldClientId = new ClientId(Guid.NewGuid());
        var userId = new UserId(Guid.NewGuid());
        var chatId = new VoiceChatId(Guid.NewGuid());
        Client oldClient = new Client(
            oldClientId,
            userId,
            chatId);
        Client client = new Client(
            new ClientId(Guid.NewGuid()),
            userId,
            null);
            
        VoiceChat chat = new VoiceChat(chatId);
        chat.Connect(oldClient);

        var voiceChatRepository = new Mock<IVoiceChatRepository>();
        voiceChatRepository.Setup(x => x.getById(
            chat.Id
        )).Returns(
            chat
        );

        var clientRepository = new Mock<IClientRepository>();
        clientRepository.Setup(x => x.getById(
            client.Id
        )).Returns(
            client
        );

        clientRepository.Setup(x => x.getById(
            oldClient.Id
        )).Returns(
            oldClient
        );

        new VoiceService(
            clientRepository.Object,
            voiceChatRepository.Object,
            null
        ).connect(chat, client);
        Assert.DoesNotContain(oldClient.Id, chat.Members.Select(x => x.ClientId).ToList());
        Assert.Contains(client.Id, chat.Members.Select(x => x.ClientId).ToList());
        Assert.Equal(chat.Id, client.VoiceChatId);
        Assert.Null(oldClient.VoiceChatId);
    }
}