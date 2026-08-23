using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;

namespace Domain.Services.ChannelManagement;

/// <summary>
/// Контекст удаления текстового канала
/// </summary>
public sealed class DeleteTextChannelContext
{
    /// <summary>
    /// Сервер, в котором выполняется удаления текстового канала
    /// </summary>
    public Server Server { get; }

    /// <summary>
    /// Текстовый канал
    /// </summary>
    public TextChannel Channel { get; }

    /// <summary>
    /// Пользователь, выполняющий удаление канала
    /// </summary>
    public User ActingUser { get; }

    /// <summary>
    /// Конструктор контекста
    /// </summary>
    /// <param name="server"><see cref="Server"/></param>
    /// <param name="channel"><see cref="Channel"/></param>
    /// <param name="actingUser"><see cref="ActingUser"/></param>
    /// <exception cref="ArgumentException">ошибки предоставления аргументов при создании контекста</exception>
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
