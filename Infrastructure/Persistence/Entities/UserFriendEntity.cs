using Domain.Aggregates.User;

namespace Infrastructure.Persistence.Entities;

public class UserFriendEntity
{
    public UserId UserId { get; set; } = null!;
    public UserId FriendUserId { get; set; } = null!;
}