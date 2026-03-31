using Domain.Aggregates.User;

namespace Infrastructure.Persistence.Entities;

public class UserEntity
{
    public UserId Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Avatar { get; set; } = "";
    public ICollection<UserFriendEntity> Friends { get; set; } = new List<UserFriendEntity>();

    public ICollection<UserFriendRequestEntity> FriendRequests { get; set; } = new List<UserFriendRequestEntity>();
    public ICollection<UserServerMembershipEntity> Servers { get; set; } = new List<UserServerMembershipEntity>();
}