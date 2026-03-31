using Domain.Aggregates.Message;

namespace Infrastructure.Persistence.Entities;

public class MessageAttachmentEntity
{
    public Guid Id { get; set; }
    public MessageId MessageId { get; set; } = null!;
    public MessageAttachmentType Type { get; set; }
    public string Src { get; set; } = null!;
    public int Size { get; set; }
}