using System.Threading.Channels;
using ApplicationLayer.Socket.Server;
using ApplicationLayer.Socket.Server.BroadcastJob;
using Domain;
using Domain.Events.TextChannel;

namespace Infrastructure.Socket.Server;

public sealed class ChannelCreatedEventSubscriber(
    Channel<ServerBroadcastJob> broadcastChannel
) : ISubscriber<ChannelCreatedEvent>
{
    public async Task Handle(ChannelCreatedEvent @event)
    {
        string channelType = @event.ChannelType switch
        {
            ChannelCreatedEventChannelType.TEXTCHANNEL => "textchannel",
            ChannelCreatedEventChannelType.VOICECHANNEL => "voicechannel",
            _ => throw new ArgumentOutOfRangeException("Invalid channel type")
        };

        await broadcastChannel.Writer.WriteAsync(
            new ChannelCreatedBroadcastJob(
                @event.ServerId,
                @event.ChannelId,
                @event.Name,
                @event.IsPrivate,
                channelType
            ),
            CancellationToken.None);
    }
}