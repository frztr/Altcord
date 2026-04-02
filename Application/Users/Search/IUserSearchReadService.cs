using ApplicationLayer.Common;
using ApplicationLayer.Users.GetInfo;

namespace ApplicationLayer.Users.Search;

public interface IUserSearchReadService
{
    Task<ResultSet<SimpleUserDto>> FindByUsername(string username, int skip, int take);
}