using Domain.Aggregates.Server;

namespace Domain.Services;

/// <summary>
/// Сервис управления пользователями на сервере
/// </summary>
public interface IServerMembershipService
{
    /// <summary>
    /// Получить количество пользователей на сервере
    /// </summary>
    /// <param name="serverId">идентификатор сервера</param>
    /// <returns>кол-во пользователей</returns>
    public long GetMemberCount(ServerId serverId);


}
