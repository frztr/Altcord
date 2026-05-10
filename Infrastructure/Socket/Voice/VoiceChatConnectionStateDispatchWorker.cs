using System.Threading.Channels;
using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Socket.Voice;
using Domain.Aggregates.User;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Socket.Voice;

public sealed class VoiceChatConnectionStateDispatchWorker(
    Channel<VoiceChatConnectionStateNotification> channel,
    ISocketSessionService socketSessionService,
    ISocketPushGateway socketPushGateway,
    ILogger<VoiceChatConnectionStateDispatchWorker> logger
) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (VoiceChatConnectionStateNotification n in channel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                HashSet<string> connectionIds = [];
                foreach (UserId uid in n.RecipientUserIds)
                {
                    foreach (string cid in socketSessionService.GetUserConnections(uid))
                        connectionIds.Add(cid);
                }
                await socketPushGateway.PushToConnections(
                    connectionIds.ToList(),
                    n.HubMethod,
                    n.Payload,
                    stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Realtime dispatch failed for voice chat connection state ({HubMethod})",
                    n.HubMethod);
            }
        }
    }
}
