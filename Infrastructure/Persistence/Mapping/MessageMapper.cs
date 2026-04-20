using Domain.Aggregates.Message;
using Infrastructure.Persistence.Entities;

namespace Infrastructure.Persistence.Mapping;

public sealed class MessageMapper : IEntityMapper<Message, MessageEntity>
{
    public MessageEntity ToEntity(Message domain)
    {
        var (chatId, chatKind) = PersistenceIdResolver.ToChatRef(domain.ChatId);
        var entity = new MessageEntity
        {
            Id = domain.Id,
            FromUserId = domain.From,
            DateTimeSent = domain.DateTimeSent,
            IsDeleted = domain.IsDeleted,
            ChatRef = new ChatRefEntity { ChatId = chatId, ChatKind = chatKind }
        };
        switch (domain)
        {
            case TextMessage text:
                entity.Kind = MessageKindEntity.Text;
                entity.Text = text.Text;
                break;
            case ImageMessage image:
                entity.Kind = MessageKindEntity.Image;
                entity.Attachments = image.Attachments.Select(image => ToAttachmentEntity(entity.Id, image)).ToList();
                break;
            case FileMessage file:
                entity.Kind = MessageKindEntity.File;
                entity.Attachments = file.Attachments.Select(file => ToAttachmentEntity(entity.Id, file)).ToList();
                break;
            default:
                throw new NotSupportedException($"Unsupported message type: {domain.GetType().Name}");
        }

        return entity;
    }

    public Message ToDomain(MessageEntity entity)
    {
        var chatId = PersistenceIdResolver.ToChatId(entity.ChatRef.ChatId, entity.ChatRef.ChatKind);
        return entity.Kind switch
        {
            MessageKindEntity.Text =>
                TextMessage.Create(entity.Id, chatId, entity.FromUserId, entity.Text ?? string.Empty,
                        entity.DateTimeSent,
                        entity.IsDeleted)
                    .UnwrapOrThrow("TextMessage"),
            MessageKindEntity.Image =>
                ImageMessage.Create(entity.Id, chatId, entity.FromUserId, entity.DateTimeSent,
                        entity.Attachments.Select(ToAttachmentDomain).ToList(), entity.IsDeleted)
                    .UnwrapOrThrow("ImageMessage"),
            MessageKindEntity.File =>
                FileMessage.Create(entity.Id, chatId, entity.FromUserId, entity.DateTimeSent,
                        entity.Attachments.Select(ToAttachmentDomain).ToList(), entity.IsDeleted)
                    .UnwrapOrThrow("FileMessage"),
            _ => throw new NotSupportedException($"Unsupported message kind: {entity.Kind}")
        };
    }

    private static MessageAttachmentEntity ToAttachmentEntity(MessageId messageId, MessageAttachment a) => new()
    {
        Id = Guid.NewGuid(),
        MessageId = messageId,
        Type = a.Type,
        Src = a.Src,
        Size = a.Size
    };

    private static MessageAttachment ToAttachmentDomain(MessageAttachmentEntity e) =>
        MessageAttachment.Create(e.Type, e.Src, e.Size).UnwrapOrThrow("MessageAttachment");

    public void ApplyToTracked(Message domain, MessageEntity entity)
    {
        var mapped = ToEntity(domain);
        entity.ChatRef = mapped.ChatRef;
        entity.FromUserId = mapped.FromUserId;
        entity.DateTimeSent = mapped.DateTimeSent;
        entity.IsDeleted = mapped.IsDeleted;
        entity.Kind = mapped.Kind;
        entity.Text = mapped.Text;
        entity.Attachments = mapped.Attachments;
    }
}