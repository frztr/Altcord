using System.Threading.Channels;
using ApplicationLayer.Socket.Server.BroadcastJob;
using Domain;
using Domain.Events.User;

namespace Infrastructure.Socket.Server;

public sealed class UserLeftServerEventSubscriber(
    Channel<ServerBroadcastJob> broadcastChannel
) : ISubscriber<UserLeftServerEvent>
{
    public async Task Handle(UserLeftServerEvent @event)
    {
        await broadcastChannel.Writer.WriteAsync(
            new UserLeftServerBroadcastJob(
                @event.ServerId,
                @event.UserId),
            CancellationToken.None);
    }
}