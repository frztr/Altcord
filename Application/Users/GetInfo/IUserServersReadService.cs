using Domain.Aggregates.User;

namespace ApplicationLayer.Users.GetInfo;

public interface IUserServersReadService
{
    Task<IReadOnlyList<UserServerDto>> GetUserServers(UserId userId);
}