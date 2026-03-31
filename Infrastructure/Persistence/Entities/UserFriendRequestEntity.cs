using Domain.Aggregates.User;

namespace Infrastructure.Persistence.Entities;

public class UserFriendRequestEntity
{
    public UserId UserId { get; set; } = null!;
    public UserId OtherUserId { get; set; } = null!;
    public FriendRequestDirectionEntity Direction { get; set; }
}