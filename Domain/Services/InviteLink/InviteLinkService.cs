using Domain.Aggregates.InviteLink;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Services.ServerAuth;
using Domain.Utils;

namespace Domain.Services.InviteLink;

/// <summary>
/// Сервис для управления приглашениями на сервер
/// </summary>
/// <param name="serverAuthService">сервис авторизации пользователей на сервере</param>
public class InviteLinkService(
    ServerAuthService serverAuthService
)
{
    /// <summary>
    /// Создать приглашение на сервер
    /// </summary>
    /// <param name="id">идентификатор приглашения</param>
    /// <param name="server">сервер</param>
    /// <param name="user">получатель приглашения</param>
    /// <param name="expired">дата и время истечения</param>
    /// <returns>результат создания на сервер</returns>
    public Result<Aggregates.InviteLink.InviteLink> CreateInviteLink(
        InviteLinkId id,
        Server server,
        User user,
        DateTime? expired
    )
    {
        var result = serverAuthService.Authorize(new ServerAuthContext(user, server));
        if (result.IsFailure)
            return Result<Aggregates.InviteLink.InviteLink>.Failure(result.Error);
        if (!result.Value.Contains(ServerPermission.Inviting))
            return Result<Aggregates.InviteLink.InviteLink>.Failure(
                "Пользователь не может создать приглашение на данном сервере.");
        return Aggregates.InviteLink.InviteLink.Create(
            id,
            server.Id,
            expired
        );
    }
}
