using ApplicationLayer.Common;
using ApplicationLayer.DTO;
using Domain.Aggregates.User;

namespace ApplicationLayer.Users.GetInfo;

public interface IUserFriendReadService
{
    public Task<ResultSet<SimpleUserDto>> GetUserFriends(UserId userId, int skip = 0, int? take = null);
}