using System.Threading.Channels;
using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Socket.ChatMessageSentPublishing;
using Domain.Aggregates.User;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Socket.Chat;

public sealed class ChatSendDispatchWorker(
    Channel<ChatMessageNotification> channel,
    ISocketSessionService socketSessionService,
    ISocketPushGateway socketPushGateway,
    ILogger<ChatSendDispatchWorker> logger
) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (ChatMessageNotification n in channel.Reader.ReadAllAsync(stoppingToken))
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
                    "chat.message.created",
                    n.Event,
                    stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Realtime dispatch failed for chat {ChatId}", n.Event.ChatId);
            }
        }
    }
}