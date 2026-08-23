using Domain.Aggregates.Server;
using Domain.Aggregates.User;

namespace Domain.Repositories;

/// <summary>
/// Класс для постраничного извлечения списка пользователей сервера
/// </summary>
public interface IServerMembershipUserIdBatchReader
{
    /// <summary>
    /// Извлечь список идентификаторов пользователей постранично
    /// </summary>
    /// <param name="serverId">идентификатор сервера</param>
    /// <param name="batchSize">размер извлекаемой выборки</param>
    /// <param name="cancellationToken"><see cref="CancellationToken"/></param>
    /// <returns>выборка идентификаторов участников сервера</returns>
    Task<IReadOnlyList<UserId>> GetNextMemberUserIdsAsync(
        ServerId serverId,
        int batchSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Извлечь список идентификаторов пользователей постранично после определенного пользователя
    /// </summary>
    /// <param name="serverId">идентификатор сервера</param>
    /// <param name="afterUserId">идентификатор пользователя после которого должна выполняться выборка</param>
    /// <param name="batchSize">размер извлекаемой выборки</param>
    /// <param name="cancellationToken"><see cref="CancellationToken"/></param>
    /// <returns>выборка идентификаторов участников сервера после определенного пользователя</returns>
    Task<IReadOnlyList<UserId>> GetMemberUserIdsPageAsync(
        ServerId serverId,
        UserId? afterUserId,
        int batchSize,
        CancellationToken cancellationToken = default);
}
