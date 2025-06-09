using Domain;
using Domain.Aggregates.ChatAggregate;
using Domain.Aggregates.MessageAggregate;
using Domain.Aggregates.UserAggregate;
using Domain.Events;
using Domain.Repositories;
using Domain.Services;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Test.Domain.Services.Chatting;

public class ChatAddMessageTests
{
    private MoqMessageAddedEventHandler moqHandler;
    public ChatAddMessageTests()
    {
        this.moqHandler = new MoqMessageAddedEventHandler();
        var provider = new ServiceCollection()
        .AddSingleton<IHandler<MessageSentEvent>>(this.moqHandler)
        .BuildServiceProvider();
        DomainEventPublisher.Init(provider);
    }

    [Fact]
    public void Test1()
    {
        Chat chat = new Chat(new ChatId(Guid.NewGuid()));

        UserId userId = new UserId(Guid.NewGuid());

        var chatMock = new Mock<IChatRepository>();
        var messageMock = new Mock<IMessageRepository>();
        var ex = Assert.Throws<Exception>(() => chat.SendMessage(chat, userId));
        Assert.Equal("Сообщение не может быть пустым.", ex.Message);
    }

    [Fact]
    public void Test2()
    {
        Chat chat = new Chat(new ChatId(Guid.NewGuid()));

        UserId userId = new UserId(Guid.NewGuid());

        List<MessageAttachment> attachments = new List<MessageAttachment>();

        var chatMock = new Mock<IChatRepository>();
        var messageMock = new Mock<IMessageRepository>();
        var ex = Assert.Throws<Exception>(() => chat.SendMessage(
            chat,
            userId,
            "",
            attachments
        ));
        Assert.Equal("Сообщение не может быть пустым.", ex.Message);
    }

    [Fact]
    public void Test3()
    {
        

        Chat chat = new Chat(new ChatId(Guid.NewGuid()));

        UserId userId = new UserId(Guid.NewGuid());

        List<MessageAttachment> attachments = new List<MessageAttachment>();
        attachments.AddRange(Enumerable.Repeat(new MessageAttachment()
        {
            Type = MessageAttachmentType.IMAGE,
            Src = "image.jpg",
            Size = 1
        }, 15));
        attachments.AddRange(Enumerable.Repeat(new MessageAttachment()
        {
            Type = MessageAttachmentType.FILE,
            Src = "file.txt",
            Size = 1
        }, 11));

        chat.SendMessage(
            chat,
            userId,
            "text",
            attachments
        );
        Assert.Equal(6, moqHandler.CallCount);
    }

    public class MoqMessageAddedEventHandler : IHandler<MessageSentEvent>
    {
        private int calls = 0;
        public int CallCount { get => calls; }
        public void Handle(MessageSentEvent _event)
        {
            calls++;
        }
    }
}