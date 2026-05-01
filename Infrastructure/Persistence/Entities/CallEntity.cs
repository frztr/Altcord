using Domain.Aggregates.CallAggregate;

namespace Infrastructure.Persistence.Entities;

public class CallEntity
{
    public CallId Id { get; set; } = null!;
    public RoomRefEntity RoomRef { get; set; } = new();
    public CallStatus Status { get; set; }
    public DateTime? DateTimeBegan { get; set; }
    public DateTime? DateTimeEnd { get; set; }
    
    public ICollection<CallClientEntity> Clients { get; set; } = new List<CallClientEntity>();
}