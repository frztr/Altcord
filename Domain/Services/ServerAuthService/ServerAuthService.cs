using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Utils;

namespace Domain.Services.ServerAuthService;

/// <summary>
/// Сервис авторизации на сервере
/// </summary>
public sealed class ServerAuthService
{
    /// <summary>
    /// Авторизация пользователя на сервере
    /// </summary>
    /// <param name="server">сервер</param>
    /// <param name="user">пользователь</param>
    /// <returns>список полномочий пользователя на сервере</returns>
    public Result<List<ServerPermission>> Authorize(Server server, User user)
    {
        ArgumentNullException.ThrowIfNull(server);
        ArgumentNullException.ThrowIfNull(user);
        if (!user.Servers.Contains(server.Id))
            return Result<List<ServerPermission>>.Failure("Пользователь не находится на данном сервере.");


        var permissions = new List<ServerPermission>();
        if (Equals(server.Owner, user.Id))
            permissions.Add(ServerPermission.MANAGING_CHANNELS);

        permissions.Add(ServerPermission.INVITING);

        return Result<List<ServerPermission>>.Success(permissions);
    }
}
