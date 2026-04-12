using ApplicationLayer.Server.Delete;
using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Socket.Server.Deleted;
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
        var socketPayload = new ServerDeletedSocketDto(serverId.Value);
        while (true)
        {
            using IServiceScope scope = scopeFactory.CreateScope();
            IServerMembershipUserIdBatchReader batchReader =
                scope.ServiceProvider.GetRequiredService<IServerMembershipUserIdBatchReader>();
            IUserRepository userRepository =
                scope.ServiceProvider.GetRequiredService<IUserRepository>();
            ISocketSessionService socketSessionService =
                scope.ServiceProvider.GetRequiredService<ISocketSessionService>();
            ISocketPushGateway socketPushGateway =
                scope.ServiceProvider.GetRequiredService<ISocketPushGateway>();
            IReadOnlyList<UserId> batch =
                await batchReader.GetNextMemberUserIdsAsync(serverId, BatchSize, CancellationToken.None);
            if (batch.Count == 0)
                break;
            HashSet<string> connectionIds = [];
            foreach (UserId userId in batch)
            {
                User? user = userRepository.FindById(userId);
                if (user is null)
                    continue;
                user.RemoveServerMembershipForDeletedServer(serverId);
                userRepository.Save(user);
                foreach (string connectionId in socketSessionService.GetUserConnections(userId))
                    connectionIds.Add(connectionId);
            }
            if (connectionIds.Count > 0)
            {
                await socketPushGateway.PushToConnections(
                    connectionIds.ToList(),
                    "server.deleted",
                    socketPayload,
                    CancellationToken.None);
            }
        }
    }
}