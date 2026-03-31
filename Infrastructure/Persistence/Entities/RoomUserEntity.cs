using Domain.Aggregates.User;

namespace Infrastructure.Persistence.Entities;

public class RoomUserEntity
{
    public Guid RoomId { get; set; }
    public UserId UserId { get; set; } = null!;
}