using Domain.Aggregates.Message;
using Domain.Utils;

namespace DomainTests.Aggregates.Message;

public class MessageAttachmentTests
{
    [Fact]
    public void MessageAttachmentCreateFailNoPath()
    {
        Result<MessageAttachment> attachment = MessageAttachment.Create(
            MessageAttachmentType.FILE,
            "",
            1
        );
        Assert.True(attachment.IsFailure);
        Assert.Equal("Путь к файлу не может быть пустым.", attachment.Error);
    }

    [Fact]
    public void MessageAttachmentCreateFailBadSize()
    {
        Result<MessageAttachment> attachmentResult = MessageAttachment.Create(
            MessageAttachmentType.FILE,
            "path_to_file",
            -1
        );
        Assert.True(attachmentResult.IsFailure);
        Assert.Equal("Размер файла не может быть равен или менее нуля.", attachmentResult.Error);
    }

    [Fact]
    public void MessageAttachmentCreateFailTooLargeSize()
    {
        Result<MessageAttachment> attachment = MessageAttachment.Create(
            MessageAttachmentType.FILE,
            "path_to_file",
            1000000000
        );
        Assert.True(attachment.IsFailure);
        Assert.Equal("Размер файла не может превышать 100Мбайт.", attachment.Error);
    }

    [Fact]
    public void MessageAttachmentCreateSuccess()
    {
        MessageAttachment attachment = MessageAttachment.Create(
            MessageAttachmentType.IMAGE,
            "src.jpg",
            10000
        ).Value;
        Assert.Equal("src.jpg", attachment.Src);
        Assert.Equal(10000, attachment.Size);
    }
}