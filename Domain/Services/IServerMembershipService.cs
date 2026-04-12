using Domain.Aggregates.Server;
using Domain.Aggregates.User;

namespace Domain.Services;

/// <summary>
/// Сервис управления пользователями на сервере
/// </summary>
public interface IServerMembershipService
{
    /// <summary>
    /// Получить кол-во пользователей на сервере
    /// </summary>
    /// <param name="serverId">идентификатор сервера</param>
    /// <returns>кол-во пользователей</returns>
    public long GetMemberCount(ServerId serverId);

    Task<IReadOnlyList<UserId>> GetMemberUserIdsAsync(ServerId serverId, CancellationToken ct);

}
