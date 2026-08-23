using Domain.Aggregates.Message;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Utils;

namespace DomainTests.Aggregates.Message;

public class ImageMessageTests
{
    [Fact]
    public void ImageMessageCreateFailTooManyAttachments()
    {
        Result<ImageMessage> result = ImageMessage.Create(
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
        Assert.Equal("Сообщение не может содержать более 10 изображений.", result.Error);
    }

    [Fact]
    public void ImageMessageCreateFailBadAttachment()
    {
        Result<ImageMessage> result = ImageMessage.Create(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            DateTime.UtcNow,
            Enumerable.Repeat(MessageAttachment.Create(
                MessageAttachmentType.File,
                "image.jpg",
                1
            ).Value, 11).ToList()
        );
        Assert.True(result.IsFailure);
        Assert.Equal("Данное сообщение может содержать только изображения.", result.Error);
    }
}