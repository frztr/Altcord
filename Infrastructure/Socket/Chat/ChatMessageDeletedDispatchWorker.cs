using System.Threading.Channels;
using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Socket.ChatMessageSentPublishing;
using Domain.Aggregates.User;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Socket.Chat;

public sealed class ChatMessageDeletedDispatchWorker(
    Channel<ChatMessageDeletedNotification> channel,
    ISocketSessionService socketSessionService,
    ISocketPushGateway socketPushGateway,
    ILogger<ChatMessageDeletedDispatchWorker> logger
) : BackgroundService
{
    private const string HubMethod = "chat.message.deleted";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (ChatMessageDeletedNotification n in channel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                HashSet<string> connectionIds = [];
                foreach (Guid uid in n.RecipientUserIds)
                {
                    foreach (string cid in socketSessionService.GetUserConnections(new UserId(uid)))
                        connectionIds.Add(cid);
                }

                await socketPushGateway.PushToConnections(
                    connectionIds.ToList(),
                    HubMethod,
                    n.Event,
                    stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Realtime dispatch failed for chat.message.deleted in chat {ChatId}",
                    n.Event.ChatId);
            }
        }
    }
}