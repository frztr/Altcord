using ApplicationLayer.Common;
using ApplicationLayer.DTO;

namespace ApplicationLayer.Users.Search;

public interface IUserSearchReadService
{
    Task<ResultSet<SimpleUserDto>> FindByUsername(string username, int skip, int take);
}