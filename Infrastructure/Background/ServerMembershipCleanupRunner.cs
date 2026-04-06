using ApplicationLayer.Server.Delete;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Background;

public sealed class ServerMembershipCleanupRunner(
    IServiceScopeFactory scopeFactory,
    ILogger<ServerMembershipCleanupRunner> logger
) : IServerMembershipCleanupRunner
{
    private const int BatchSize = 1000;
    public void Start(ServerId serverId)
    {
        _ = RunAsync(serverId);
    }
    
    internal Task RunToCompletionForTestsAsync(ServerId serverId) => RunCoreAsync(serverId);
    private async Task RunAsync(ServerId serverId)
    {
        try
        {
            await RunCoreAsync(serverId);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Очистка членства для сервера {ServerId} завершилась с ошибкой", serverId.Value);
        }
    }
    private async Task RunCoreAsync(ServerId serverId)
    {
        while (true)
        {
            using IServiceScope scope = scopeFactory.CreateScope();
            IServerMembershipUserIdBatchReader batchReader =
                scope.ServiceProvider.GetRequiredService<IServerMembershipUserIdBatchReader>();
            IUserRepository userRepository =
                scope.ServiceProvider.GetRequiredService<IUserRepository>();
            IReadOnlyList<UserId> batch =
                await batchReader.GetNextMemberUserIdsAsync(serverId, BatchSize, CancellationToken.None);
            if (batch.Count == 0)
                break;
            foreach (UserId userId in batch)
            {
                User? user = userRepository.FindById(userId);
                if (user is null)
                    continue;
                user.RemoveServerMembershipForDeletedServer(serverId);
                userRepository.Save(user);
            }
        }
    }
}