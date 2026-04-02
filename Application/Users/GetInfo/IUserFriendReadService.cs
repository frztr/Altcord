using Domain.Aggregates.User;

namespace ApplicationLayer.Users.GetInfo;

public interface IUserFriendReadService
{
    public Task<IReadOnlyList<SimpleUserDto>> GetUserFriends(UserId userId, int skip = 0, int take = 100);
}