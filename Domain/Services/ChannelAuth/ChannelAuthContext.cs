using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Entities.Channel;
using Domain.Services.ServerAuth;

namespace Domain.Services.ChannelAuth;

/// <summary>
/// Контекст авторизации в канале
/// </summary>
public class ChannelAuthContext : ServerAuthContext
{
    /// <summary>
    /// Канал для авторизации
    /// </summary>
    public Channel Channel { get; }

    /// <summary>
    /// Конструктор контекста
    /// </summary>
    /// <param name="user">пользователь, проходящий авторизацию</param>
    /// <param name="server">сервер, к которому принадлежит данный канал</param>
    /// <param name="channel">канал, в котором выполняется авторизация</param>
    public ChannelAuthContext(User user, Server server, Channel channel) : base(user, server)
    {
        ArgumentNullException.ThrowIfNull(channel);
        this.Channel = channel;
    }
}
