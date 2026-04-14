using System.Threading.Channels;
using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Socket.Server.BroadcastJob;
using ApplicationLayer.Socket.Server.Channel;
using ApplicationLayer.Socket.Server.MemberJoined;
using ApplicationLayer.Socket.Server.MemberLeaved;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Socket.Server;

public sealed class ServerBroadcastWorker(
    Channel<ServerBroadcastJob> channel,
    IServiceScopeFactory scopeFactory,
    ILogger<ServerBroadcastWorker> logger
) : BackgroundService
{
    private const int BatchSize = 1000;
    private const string HubTextChannelCreated = "channel.created";
    private const string HubTextChannelDeleted = "channel.deleted";
    private const string HubMemberJoined = "server.member.joined";
    private const string HubMemberLeaved = "server.member.left";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (ServerBroadcastJob job in channel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await ProcessJobAsync(job, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Server realtime broadcast failed for server {ServerId}, job {JobType}",
                    GetServerId(job).Value,
                    job.GetType().Name);
            }
        }
    }

    private async Task ProcessJobAsync(ServerBroadcastJob job, CancellationToken ct)
    {
        using IServiceScope scope = scopeFactory.CreateScope();
        IServerMembershipUserIdBatchReader batchReader =
            scope.ServiceProvider.GetRequiredService<IServerMembershipUserIdBatchReader>();
        ISocketSessionService socketSession =
            scope.ServiceProvider.GetRequiredService<ISocketSessionService>();
        ISocketPushGateway pushGateway =
            scope.ServiceProvider.GetRequiredService<ISocketPushGateway>();
        switch (job)
        {
            case ChannelCreatedBroadcastJob j:
                await BroadcastToServerMembersAsync(
                    j.ServerId,
                    excludeUserId: null,
                    HubTextChannelCreated,
                    new ChannelCreatedSocketDto(
                        j.ChannelId.Value,
                        j.Name,
                        j.ServerId.Value,
                        j.IsPrivate,
                        j.ChannelType),
                    batchReader,
                    socketSession,
                    pushGateway,
                    ct);
                return;
            case ChannelDeletedBroadcastJob j:
                await BroadcastToServerMembersAsync(
                    j.ServerId,
                    excludeUserId: null,
                    HubTextChannelDeleted,
                    new ChannelDeletedSocketDto(
                        j.ChannelId.Value,
                        j.ServerId.Value),
                    batchReader,
                    socketSession,
                    pushGateway,
                    ct);
                return;
            case UserJoinedServerBroadcastJob j:
                await BroadcastToServerMembersAsync(
                    j.ServerId,
                    excludeUserId: new UserId(j.JoinedUser.Id),
                    HubMemberJoined,
                    new ServerMemberJoinedSocketDto(j.ServerId.Value, j.JoinedUser),
                    batchReader,
                    socketSession,
                    pushGateway,
                    ct);
                return;
            case UserLeftServerBroadcastJob j:
                await BroadcastToServerMembersAsync(
                    j.ServerId,
                    excludeUserId: j.LeftUser,
                    HubMemberLeaved,
                    new ServerMemberLeavedSocketDto(j.ServerId.Value, j.LeftUser.Value),
                    batchReader,
                    socketSession,
                    pushGateway,
                    ct);
                return;
            default:
                throw new InvalidOperationException($"Unknown broadcast job: {job.GetType().FullName}");
        }
    }

    private static ServerId GetServerId(ServerBroadcastJob job) =>
        job switch
        {
            ChannelCreatedBroadcastJob j => j.ServerId,
            ChannelDeletedBroadcastJob j => j.ServerId,
            UserJoinedServerBroadcastJob j => j.ServerId,
            UserLeftServerBroadcastJob j => j.ServerId,
            _ => throw new InvalidOperationException($"Unknown broadcast job: {job.GetType().FullName}")
        };

    private static async Task BroadcastToServerMembersAsync(
        ServerId serverId,
        UserId? excludeUserId,
        string hubMethod,
        object payload,
        IServerMembershipUserIdBatchReader batchReader,
        ISocketSessionService socketSession,
        ISocketPushGateway pushGateway,
        CancellationToken ct)
    {
        UserId? afterUserId = null;
        while (true)
        {
            IReadOnlyList<UserId> batch =
                await batchReader.GetMemberUserIdsPageAsync(serverId, afterUserId, BatchSize, ct);
            if (batch.Count == 0)
                break;
            afterUserId = batch.Last();
            List<string> connectionIds = CollectConnectionIds(batch, excludeUserId, socketSession);
            if (connectionIds.Count == 0)
                continue;
            await pushGateway.PushToConnections(connectionIds, hubMethod, payload, ct);
        }
    }

    private static List<string> CollectConnectionIds(
        IReadOnlyList<UserId> batch,
        UserId? excludeUserId,
        ISocketSessionService socketSession)
    {
        Guid? exclude = excludeUserId?.Value;
        var connectionIds = new List<string>();
        foreach (UserId userId in batch)
        {
            if (exclude.HasValue && userId.Value == exclude.Value)
                continue;
            foreach (string connectionId in socketSession.GetUserConnections(userId))
                connectionIds.Add(connectionId);
        }

        return connectionIds;
    }
}