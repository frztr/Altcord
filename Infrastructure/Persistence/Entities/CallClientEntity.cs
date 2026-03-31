using Domain.Aggregates.CallAggregate;

namespace Infrastructure.Persistence.Entities;

public class CallClientEntity
{
    public CallId CallId { get; set; } = null!;
    public Guid ClientId { get; set; }
    
    public Guid UserId { get; set; }
}