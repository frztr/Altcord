using Domain;
using Domain.Aggregates.Message;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Utils;
using Microsoft.Extensions.DependencyInjection;

namespace Test;

public class MessageTests
{
    public MessageTests()
    {
        DomainEventPublisher.Init(
            new ServiceCollection().BuildServiceProvider()
        );
    }

    [Fact]
    public void TextMessageCreateFailEmptyId()
    {
        Result<TextMessage> result = TextMessage.Create(
            null,
            new VoiceChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "Текст"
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
            "Текст"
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
            "Текст"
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
            "Текст"
        ).Value;
        message.MarkAsDeleted();
        Result result = message.MarkAsDeleted();
        Assert.True(result.IsFailure);
        Assert.Equal("Сообщение уже удалено.", result.Error);
    }

    [Fact]
    public void MessageMarkDeletedSuccess()
    {
        Message message = TextMessage.Create(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "Текст"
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
            "text"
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
            "text"
        ).Value;
        message.SetText("new_text");
        Assert.Equal("new_text", message.Text);
    }
}