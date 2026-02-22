using Domain;
using Domain.Aggregates.Chat;
using Domain.Aggregates.Message;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Repositories;
using Domain.Services.ChatService;
using Domain.Utils;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Test.Domain.Services.Chatting;

[Trait("Category", "ChatTests")]
public class ChatTests
{
    private ChatService chatService;

    public ChatTests()
    {
        var messageRepository = new Mock<IMessageRepository>();
        chatService = new ChatService();

        messageRepository.Setup(x => x.GetNextId()).Returns(new MessageId(Guid.NewGuid()));
        var provider = new ServiceCollection()
            .AddSingleton<IMessageRepository>(messageRepository.Object)
            .BuildServiceProvider();
        DomainEventPublisher.Init(provider);
        DomainRegistry.Provider = provider;
    }

    private IChat GetChat()
    {
        var chatId = new TextChannelId(Guid.NewGuid());
        TextChannel textChannel = TextChannel.Create(
            chatId,
            "textChannelName",
            new ServerId(Guid.NewGuid())
        ).Value;
        return textChannel;
    }

    [Fact]
    public void ChatAddMessagesFailEmpty()
    {
        IChat chat = GetChat();
        UserId userId = new UserId(Guid.NewGuid());
        Result<List<IResult<Message>>> result = chatService.AddMessagesToChat(userId, chat);
        Assert.True(result.IsFailure);
        Assert.Equal("Сообщение не может быть пустым.", result.Error);
    }

    [Fact]
    public void ChatAddMessagesFailEmpty2()
    {
        IChat chat = GetChat();
        UserId userId = new UserId(Guid.NewGuid());
        List<MessageAttachment> attachments = new List<MessageAttachment>();

        Result<List<IResult<Message>>> addMessagesResult = chatService.AddMessagesToChat(
            userId,
            chat,
            "",
            attachments
        );
        Assert.Equal("Сообщение не может быть пустым.", addMessagesResult.Error);
    }

    [Fact]
    public void ChatAddMessagesSuccess()
    {
        IChat chat = GetChat();

        UserId userId = new UserId(Guid.NewGuid());

        List<MessageAttachment> attachments = new List<MessageAttachment>();
        attachments.AddRange(Enumerable.Repeat(MessageAttachment.Create(
            MessageAttachmentType.IMAGE,
            "image.jpg",
            1
        ).Value, 15));
        attachments.AddRange(Enumerable.Repeat(MessageAttachment.Create(
            MessageAttachmentType.FILE,
            "file.txt",
            1
        ).Value, 11));

        Result<List<IResult<Message>>> messageResults = chatService.AddMessagesToChat(
            userId,
            chat,
            "text",
            attachments
        );
        Assert.True(messageResults.IsSuccess);
        Assert.Equal(6, messageResults.Value.Count);
    }

    private List<Message> GetMessageFromResultList(Result<List<IResult<Message>>> result)
    {
        return result.Value.Select(x => x.Value).ToList();
    }

    [Fact]
    public void ChannelSendMessageSuccess()
    {
        var userId = new UserId(Guid.NewGuid());
        var chat = GetChat();
        var messageRepo = new Mock<IMessageRepository>();
        messageRepo.Setup(x => x.GetNextId()).Returns(() => new MessageId(Guid.NewGuid())
        );
        DomainRegistry.Provider = new ServiceCollection()
            .AddSingleton<IMessageRepository>(messageRepo.Object)
            .BuildServiceProvider();

        Result<List<IResult<Message>>> chatMessagesResult = chatService.AddMessagesToChat(
            userId,
            chat,
            "Hello",
            new List<MessageAttachment>()
            {
                MessageAttachment.Create(
                    MessageAttachmentType.IMAGE,
                    "img.jpg",
                    10
                ).Value,
                MessageAttachment.Create(
                    MessageAttachmentType.FILE,
                    "file.txt",
                    20
                ).Value
            }
        );

        Assert.True(chatMessagesResult.IsSuccess);
        Assert.All(chatMessagesResult.Value, result => Assert.True(result.IsSuccess));
    }
}