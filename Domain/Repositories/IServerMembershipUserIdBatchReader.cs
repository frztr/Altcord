using Domain.Aggregates.Server;
using Domain.Aggregates.User;

namespace Domain.Repositories;

public interface IServerMembershipUserIdBatchReader
{
    Task<IReadOnlyList<UserId>> GetNextMemberUserIdsAsync(
        ServerId serverId,
        int batchSize,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserId>> GetMemberUserIdsPageAsync(
        ServerId serverId,
        UserId? afterUserId,
        int batchSize,
        CancellationToken cancellationToken = default);
}
