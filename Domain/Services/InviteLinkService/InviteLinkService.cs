using Domain.Aggregates.InviteLink;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Utils;

namespace Domain.Services.InviteLinkService;

/// <summary>
/// Сервис для управления приглашениями на сервер
/// </summary>
/// <param name="serverAuthService">сервис авторизации пользователей на сервере</param>
public class InviteLinkService(
    ServerAuthService.ServerAuthService serverAuthService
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
    public Result<InviteLink> CreateInviteLink(
        InviteLinkId id,
        Server server,
        User user,
        DateTime? expired
    )
    {
        var result = serverAuthService.Authorize(server, user);
        if (result.IsFailure)
            return Result<InviteLink>.Failure(result.Error);
        if (!result.Value.Contains(ServerPermission.INVITING))
            return Result<InviteLink>.Failure("Пользователь не может создать приглашение на данном сервере.");
        return InviteLink.Create(
            id,
            server.Id,
            expired
        );
    }
}