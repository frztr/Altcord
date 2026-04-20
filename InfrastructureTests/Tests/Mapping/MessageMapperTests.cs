using Domain.Aggregates.Chat;
using Domain.Aggregates.Message;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;

namespace InfrastructureTests.Tests.Mapping;

public sealed class MessageMapperTests
{
    private readonly MessageMapper _mapper = new();

    [Fact]
    public void ToEntityMapsTextMessageKindAndText()
    {
        TextMessage message = TextMessage.Create(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "hello",
            DateTime.UtcNow,
            true
        ).Value;
        MessageEntity entity = _mapper.ToEntity(message);
        Assert.Equal(MessageKindEntity.Text, entity.Kind);
        Assert.Equal("hello", entity.Text);
        Assert.Equal(ChatKindEntity.TextChannel, entity.ChatRef.ChatKind);
        Assert.Equal(message.ChatId.Value, entity.ChatRef.ChatId);
        Assert.Equal(message.IsDeleted, entity.IsDeleted);
    }

    [Fact]
    public void ToDomainMapsImageMessageWithAttachments()
    {
        MessageEntity entity = new MessageEntity
        {
            Id = new MessageId(Guid.NewGuid()),
            FromUserId = new UserId(Guid.NewGuid()),
            Kind = MessageKindEntity.Image,
            ChatRef = new ChatRefEntity
            {
                ChatId = Guid.NewGuid(),
                ChatKind = ChatKindEntity.TextChannel
            },
            Attachments = new List<MessageAttachmentEntity>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Type = MessageAttachmentType.IMAGE,
                    Src = "https://image",
                    Size = 123
                }
            },
            IsDeleted = true
        };
        Message mapped = _mapper.ToDomain(entity);
        ImageMessage imageMessage = Assert.IsType<ImageMessage>(mapped);
        Assert.Single(imageMessage.Attachments);
        Assert.Equal("https://image", imageMessage.Attachments[0].Src);
        Assert.Equal(123, imageMessage.Attachments[0].Size);
        Assert.Equal(imageMessage.IsDeleted, entity.IsDeleted);
    }

    [Fact]
    public void ApplyToTrackedUpdatesTypeAndPayload()
    {
        MessageAttachment attachment = MessageAttachment.Create(
            MessageAttachmentType.FILE,
            "https://file",
            999
        ).Value;
        FileMessage domain = FileMessage.Create(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            DateTime.UtcNow,
            [attachment],
            true
        ).Value;
        MessageEntity tracked = new MessageEntity
        {
            Id = domain.Id,
            ChatRef = new ChatRefEntity { ChatId = Guid.NewGuid(), ChatKind = ChatKindEntity.Group },
            Kind = MessageKindEntity.Text,
            Text = "old",
            Attachments = new List<MessageAttachmentEntity>(),
            IsDeleted = false
        };
        _mapper.ApplyToTracked(domain, tracked);
        Assert.Equal(MessageKindEntity.File, tracked.Kind);
        Assert.Null(tracked.Text);
        Assert.Single(tracked.Attachments);
        Assert.Equal("https://file", tracked.Attachments.First().Src);
        Assert.Equal(domain.IsDeleted, tracked.IsDeleted);
    }

    [Fact]
    public void ToEntityMapsImageMessage()
    {
        MessageAttachment imageAttachment = MessageAttachment.Create(
            MessageAttachmentType.IMAGE,
            "https://image",
            123
        ).Value;
        ImageMessage message = ImageMessage.Create(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            DateTime.UtcNow,
            [imageAttachment],
            true
        ).Value;
        MessageEntity entity = _mapper.ToEntity(message);
        Assert.Equal(MessageKindEntity.Image, entity.Kind);
        Assert.Null(entity.Text);
        Assert.Single(entity.Attachments);
        MessageAttachmentEntity storedAttachment = entity.Attachments.First();
        Assert.Equal(MessageAttachmentType.IMAGE, storedAttachment.Type);
        Assert.Equal("https://image", storedAttachment.Src);
        Assert.Equal(123, storedAttachment.Size);
        Assert.Equal(message.IsDeleted, entity.IsDeleted);
    }

    [Fact]
    public void ToEntityMapsFileMessage()
    {
        MessageAttachment fileAttachment = MessageAttachment.Create(
            MessageAttachmentType.FILE,
            "https://file",
            999
        ).Value;
        FileMessage message = FileMessage.Create(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            DateTime.UtcNow,
            [fileAttachment],
            true
        ).Value;
        MessageEntity entity = _mapper.ToEntity(message);
        Assert.Equal(MessageKindEntity.File, entity.Kind);
        Assert.Null(entity.Text);
        Assert.Single(entity.Attachments);
        MessageAttachmentEntity storedAttachment = entity.Attachments.First();
        Assert.Equal(MessageAttachmentType.FILE, storedAttachment.Type);
        Assert.Equal("https://file", storedAttachment.Src);
        Assert.Equal(999, storedAttachment.Size);
        Assert.Equal(message.IsDeleted, entity.IsDeleted);
    }

    [Fact]
    public void ToEntityThrowsForUnsupportedMessageType()
    {
        FakeUnsupportedMessage unsupportedMessage = new FakeUnsupportedMessage(
            new MessageId(Guid.NewGuid()),
            new TextChannelId(Guid.NewGuid()),
            new UserId(Guid.NewGuid())
        );
        NotSupportedException exception =
            Assert.Throws<NotSupportedException>(() => _mapper.ToEntity(unsupportedMessage)
            );
        Assert.Contains("Unsupported message type", exception.Message);
    }

    private sealed class FakeUnsupportedMessage(MessageId id, IChatId chatId, UserId from, bool isDeleted = false)
        : Message(id, chatId, from, DateTime.UtcNow, isDeleted);
}