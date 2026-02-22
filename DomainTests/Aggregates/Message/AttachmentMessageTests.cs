using Domain.Aggregates.Message;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Utils;


namespace Test.Aggregates.Message.AttachmentMessageTests;

public class AttachmentMessageTests
{
    [Fact]
    public void AttachmentMessageCreateFailTooManyAttachmentTypes()
    {
        Result<ImageMessage> result = ImageMessage.Create(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            new List<MessageAttachment>()
            {
                MessageAttachment.Create(MessageAttachmentType.IMAGE, "src.jpg", 10).Value,
                MessageAttachment.Create(MessageAttachmentType.FILE, "file.txt", 1).Value
            });
        Assert.True(result.IsFailure);
        Assert.Equal("Сообщение не может хранить вложения разных типов.", result.Error);
    }

    [Fact]
    public void AttachmentMessageCreateSuccess()
    {
        List<MessageAttachment> attachments = new List<MessageAttachment>()
        {
            MessageAttachment.Create(MessageAttachmentType.IMAGE, "src.jpg", 10).Value
        };
        ImageMessage imageMessage = ImageMessage.Create(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            attachments).Value;
        Assert.Equal(attachments, imageMessage.Attachments);
    }

    [Fact]
    public void MessageCreateFailEmptyAttachments()
    {
        Result<ImageMessage> result = ImageMessage.Create(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            new List<MessageAttachment>()
        );
        Assert.True(result.IsFailure);
        Assert.Equal("Список вложений не может быть пустым.", result.Error);
    }
}