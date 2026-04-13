using System.Threading.Channels;
using ApplicationLayer.Socket.Server.BroadcastJob;
using Domain;
using Domain.Events.TextChannel;

namespace Infrastructure.Socket.Server;

public sealed class ChannelDeletedEventSubscriber(
    Channel<ServerBroadcastJob> broadcastChannel
) : ISubscriber<ChannelDeletedEvent>
{
    public async Task Handle(ChannelDeletedEvent @event)
    {
        await broadcastChannel.Writer.WriteAsync(
            new ChannelDeletedBroadcastJob(
                @event.ServerId,
                @event.Id),
            CancellationToken.None);
    }
}