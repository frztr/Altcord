using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;

namespace Domain.Services.ChannelManagement;

public sealed class DeleteTextChannelContext
{
    public Server Server { get; }
    public TextChannel Channel { get; }
    public User ActingUser { get; }
    
    public DeleteTextChannelContext(Server server, TextChannel channel, User actingUser)
    {
        ArgumentNullException.ThrowIfNull(server);
        ArgumentNullException.ThrowIfNull(channel);
        ArgumentNullException.ThrowIfNull(actingUser);
        if (!channel.ServerId.Equals(server.Id))
            throw new ArgumentException($"Канал с id {channel.ChannelId.Value} принадлежит другому серверу.");
        if (!server.TextChannels.Contains(channel.Id))
            throw new ArgumentException($"Текстовый канал {channel.ChannelId.Value} не входит в список каналов сервера.");
        Server = server;
        Channel = channel;
        ActingUser = actingUser;
    }
}
