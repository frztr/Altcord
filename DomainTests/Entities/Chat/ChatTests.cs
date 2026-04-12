using Domain.Aggregates.Chat;
using Domain.Aggregates.Message;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Repositories;
using Domain.Services.Chat;
using Domain.Utils;
using Moq;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

namespace DomainTests.Entities.Chat;

[Trait("Category", "ChatTests")]
public class ChatTests : TestBedWithDI<TestFixture>
{
    public ChatTests(ITestOutputHelper testOutputHelper, TestFixture fixture) : base(testOutputHelper, fixture)
    {
        MessageRepositoryMock
            .Setup(x => x.GetNextId())
            .Returns(() => new MessageId(Guid.NewGuid()));
    }

    [Inject] private ChatService ChatService { get; set; } = null!;

    [Inject] private Mock<IMessageRepository> MessageRepositoryMock { get; set; } = null!;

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
        Result<List<IResult<Message>>> result = ChatService.AddMessagesToChat(userId, chat);
        Assert.True(result.IsFailure);
        Assert.Equal("Сообщение не может быть пустым.", result.Error);
    }

    [Fact]
    public void ChatAddMessagesFailEmpty2()
    {
        IChat chat = GetChat();
        UserId userId = new UserId(Guid.NewGuid());
        List<MessageAttachment> attachments = new List<MessageAttachment>();

        Result<List<IResult<Message>>> addMessagesResult = ChatService.AddMessagesToChat(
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

        Result<List<IResult<Message>>> messageResults = ChatService.AddMessagesToChat(
            userId,
            chat,
            "text",
            attachments
        );
        Assert.True(messageResults.IsSuccess);
        Assert.Equal(6, messageResults.Value.Count);
    }

    [Fact]
    public void ChannelSendMessageSuccess()
    {
        var userId = new UserId(Guid.NewGuid());
        var chat = GetChat();
        var messageRepo = new Mock<IMessageRepository>();
        messageRepo.Setup(x => x.GetNextId()).Returns(() => new MessageId(Guid.NewGuid())
        );

        Result<List<IResult<Message>>> chatMessagesResult = ChatService.AddMessagesToChat(
            userId,
            chat,
            "Hello",
            [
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
            ]
        );

        Assert.True(chatMessagesResult.IsSuccess);
        Assert.All(chatMessagesResult.Value, result => Assert.True(result.IsSuccess));
    }
}