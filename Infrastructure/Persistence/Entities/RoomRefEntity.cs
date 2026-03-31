using Infrastructure.Persistence.Mapping;

namespace Infrastructure.Persistence.Entities;

public sealed class RoomRefEntity
{
    public Guid RoomId { get; set; }
    public RoomKindEntity RoomKind { get; set; }
}