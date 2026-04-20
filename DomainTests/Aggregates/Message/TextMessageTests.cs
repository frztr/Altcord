using Domain.Aggregates.Message;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Utils;

namespace DomainTests.Aggregates.Message;

public class TextMessageTests
{
    [Fact]
    public void TextMessageCreateFailEmptyText()
    {
        Result<TextMessage> result = TextMessage.Create(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "",
            DateTime.UtcNow
        );
        Assert.True(result.IsFailure);
        Assert.Equal("Текст сообщения не может быть пустым.", result.Error);
    }

    [Fact]
    public void MessageEditTextFailEmptyText()
    {
        TextMessage message = TextMessage.Create(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "Текст",
            DateTime.UtcNow
        ).Value;
        Result result = message.SetText("");
        Assert.True(result.IsFailure);
        Assert.Equal("Текст сообщения не может быть пустым.", result.Error);
    }

    [Fact]
    public void MessageEditTextFailTooLargeText()
    {
        Result<TextMessage> result = TextMessage.Create(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            String.Join("", Enumerable.Repeat(new Random().Next(50, 60), 1001)
                .Select(x => (char)x).ToList()),
            DateTime.UtcNow
        );

        Assert.True(result.IsFailure);
        Assert.Equal("Длина сообщения не может превышать 1000 символов.", result.Error);
    }

    [Fact]
    public void TextMessageCreateSuccess()
    {
        Result<TextMessage> result = TextMessage.Create(
            new MessageId(Guid.NewGuid()),
            new VoiceChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "text",
            DateTime.UtcNow
        );
        Assert.True(result.IsSuccess);
        Assert.Equal("text", result.Value.Text);
    }
}