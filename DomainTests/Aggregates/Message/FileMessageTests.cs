using Domain.Aggregates.Message;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Utils;

namespace DomainTests.Aggregates.Message;

public class FileMessageTests
{
    [Fact]
    public void FileMessageCreateFailTooManyAttachments()
    {
        Result<FileMessage> result = FileMessage.Create(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            DateTime.UtcNow,
            Enumerable.Repeat(MessageAttachment.Create(
                MessageAttachmentType.File,
                "image.src",
                1
            ).Value, 6).ToList()
        );
        Assert.True(result.IsFailure);
        Assert.Equal("Сообщение не может содержать более 5 файлов.", result.Error);
    }

    [Fact]
    public void FileMessageCreateFailBadAttachment()
    {
        Result<FileMessage> result = FileMessage.Create(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            DateTime.UtcNow,
            Enumerable.Repeat(MessageAttachment.Create(
                MessageAttachmentType.Image,
                "image.jpg",
                1
            ).Value, 11).ToList()
        );

        Assert.True(result.IsFailure);
        Assert.Equal("Данное сообщение может содержать только файлы.", result.Error);
    }
}