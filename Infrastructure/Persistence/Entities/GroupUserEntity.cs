using Domain.Aggregates.User;

namespace Infrastructure.Persistence.Entities;

public class GroupUserEntity
{
    public Guid GroupId { get; set; }
    public UserId UserId { get; set; } = null!;
    public GroupEntity Group { get; set; } = null!;
}