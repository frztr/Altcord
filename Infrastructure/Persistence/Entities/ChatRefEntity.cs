using Infrastructure.Persistence.Mapping;

namespace Infrastructure.Persistence.Entities;

public sealed class ChatRefEntity
{
    public Guid ChatId { get; set; }
    public ChatKindEntity ChatKind { get; set; }
}