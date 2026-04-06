using Domain.Aggregates.Server;
using Domain.Aggregates.User;

namespace Domain.Repositories;

public interface IServerMembershipUserIdBatchReader
{
    Task<IReadOnlyList<UserId>> GetNextMemberUserIdsAsync(
        ServerId serverId,
        int batchSize,
        CancellationToken cancellationToken = default);
}
