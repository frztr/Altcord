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
        var (chatId, chatKind) = PersistenceIdResolver.ToChatRef(domain.ChatId);
        entity.ChatRef = new ChatRefEntity { ChatId = chatId, ChatKind = chatKind };
        entity.FromUserId = domain.From;
        entity.DateTimeSent = domain.DateTimeSent;
        entity.IsDeleted = domain.IsDeleted;
        switch (domain)
        {
            case TextMessage text:
                entity.Kind = MessageKindEntity.Text;
                entity.Text = text.Text;
                ClearAttachments(entity);
                break;
            case ImageMessage image:
                entity.Kind = MessageKindEntity.Image;
                entity.Text = null;
                SyncAttachments(entity, image.Attachments);
                break;
            case FileMessage file:
                entity.Kind = MessageKindEntity.File;
                entity.Text = null;
                SyncAttachments(entity, file.Attachments);
                break;
            default:
                throw new NotSupportedException($"Unsupported message type: {domain.GetType().Name}");
        }
    }
    private void ClearAttachments(MessageEntity entity)
    {
        foreach (MessageAttachmentEntity row in entity.Attachments.ToList())
            entity.Attachments.Remove(row);
    }
    private void SyncAttachments(MessageEntity entity, List<MessageAttachment> desired)
    {
        List<MessageAttachmentEntity> current = entity.Attachments.ToList();
        var used = new HashSet<MessageAttachmentEntity>();
        foreach (MessageAttachment d in desired)
        {
            MessageAttachmentEntity? match = current.FirstOrDefault(e =>
                !used.Contains(e) && e.Type == d.Type && e.Src == d.Src && e.Size == d.Size);
            if (match is not null)
            {
                used.Add(match);
                match.MessageId = entity.Id;
                match.Type = d.Type;
                match.Src = d.Src;
                match.Size = d.Size;
            }
            else
                entity.Attachments.Add(ToAttachmentEntity(entity.Id, d));
        }
        foreach (MessageAttachmentEntity row in current.Where(e => !used.Contains(e)))
            entity.Attachments.Remove(row);
    }
}