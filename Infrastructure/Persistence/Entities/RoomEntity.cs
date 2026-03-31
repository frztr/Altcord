using Domain.Aggregates.CallAggregate;

namespace Infrastructure.Persistence.Entities;

public abstract class RoomEntity
{
    public Guid Id { get; set; }
    
    public CallId? ActiveCallId { get; set; }
    
    public ICollection<RoomUserEntity> Users { get; set; } = new List<RoomUserEntity>();
}