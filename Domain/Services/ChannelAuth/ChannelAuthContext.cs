using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Entities.Channel;
using Domain.Services.ServerAuth;

namespace Domain.Services.ChannelAuth;

public class ChannelAuthContext : ServerAuthContext
{
    public Channel Channel { get; }

    public ChannelAuthContext(User user, Server server, Channel channel) : base(user, server)
    {
        ArgumentNullException.ThrowIfNull(channel);
        this.Channel = channel;
    }
}
