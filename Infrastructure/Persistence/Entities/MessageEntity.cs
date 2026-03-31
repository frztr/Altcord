using Domain.Aggregates.Message;
using Domain.Aggregates.User;

namespace Infrastructure.Persistence.Entities;

public class MessageEntity
{
    public MessageId Id { get; set; } = null!;
    public ChatRefEntity ChatRef { get; set; } = new();
    public UserId FromUserId { get; set; } = null!;
    public DateTime DateTimeSent { get; set; }
    public bool IsDeleted { get; set; }
    public MessageKindEntity Kind { get; set; }
    public string? Text { get; set; }
    public ICollection<MessageAttachmentEntity> Attachments { get; set; } = new List<MessageAttachmentEntity>();
}