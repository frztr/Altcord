using Domain.Aggregates.Message;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Utils;

namespace DomainTests.Aggregates.Message;

public class MessageTests
{
    [Fact]
    public void TextMessageCreateFailEmptyId()
    {
        Result<TextMessage> result = TextMessage.Create(
            null,
            new VoiceChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "Текст",
            DateTime.UtcNow
        );
        Assert.True(result.IsFailure);
        Assert.Equal("Идентификатор сообщения не может быть пустым.", result.Error);
    }

    [Fact]
    public void TextMessageCreateFailEmptyChatId()
    {
        Result<TextMessage> result = TextMessage.Create(
            new MessageId(Guid.NewGuid()),
            null,
            new UserId(Guid.NewGuid()),
            "Текст",
            DateTime.UtcNow
        );
        Assert.True(result.IsFailure);
        Assert.Equal("Идентификатор чата не может быть пустым.", result.Error);
    }

    [Fact]
    public void TextMessageCreateFailEmptyUserId()
    {
        Result<TextMessage> result = TextMessage.Create(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            null,
            "Текст",
            DateTime.UtcNow
        );
        Assert.True(result.IsFailure);
        Assert.Equal("Идентификатор отправителя не может быть пустым.", result.Error);
    }

    [Fact]
    public void MessageMarkDeletedFailAlreadyDeleted()
    {
        TextMessage message = TextMessage.Create(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "Текст",
            DateTime.UtcNow
        ).Value;
        message.MarkAsDeleted();
        Result result = message.MarkAsDeleted();
        Assert.True(result.IsFailure);
        Assert.Equal("Сообщение уже удалено.", result.Error);
    }

    [Fact]
    public void MessageMarkDeletedSuccess()
    {
        Domain.Aggregates.Message.Message message = TextMessage.Create(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "Текст",
            DateTime.UtcNow
        ).Value;
        message.MarkAsDeleted();
        Assert.True(message.IsDeleted);
    }

    [Fact]
    public void MessageCreateSuccess()
    {
        var chatId = new TextChannelId(Guid.NewGuid());
        var userId = new UserId(Guid.NewGuid());
        var message = TextMessage.Create(
            new MessageId(Guid.NewGuid()),
            chatId,
            userId,
            "text",
            DateTime.UtcNow
        ).Value;
        Assert.True(message.DateTimeSent <= DateTime.UtcNow);
        Assert.Equal(message.ChatId, chatId);
        Assert.Equal(message.From, userId);
    }

    [Fact]
    public void MessageChangeTextSuccess()
    {
        var chatId = new TextChannelId(Guid.NewGuid());
        var userId = new UserId(Guid.NewGuid());
        var message = TextMessage.Create(
            new MessageId(Guid.NewGuid()),
            chatId,
            userId,
            "text",
            DateTime.UtcNow
        ).Value;
        message.SetText("new_text");
        Assert.Equal("new_text", message.Text);
    }
}