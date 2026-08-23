using Domain.Aggregates.Server;
using Domain.Aggregates.User;

namespace Domain.Services.ServerAuth;

/// <summary>
/// Контекст авторизации на сервере
/// </summary>
public class ServerAuthContext
{
    /// <summary>
    /// Пользователь, для которого выполняется авторизация
    /// </summary>
    public User User { get; }

    /// <summary>
    /// Сервер, на котором выполняется авторизация
    /// </summary>
    public Server Server { get; }

    /// <summary>
    /// Конструктор контекста
    /// </summary>
    /// <param name="user"><see cref="User"/></param>
    /// <param name="server"><see cref="Server"/></param>
    public ServerAuthContext(User user, Server server)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(server);
        this.User = user;
        this.Server = server;
    }
}
