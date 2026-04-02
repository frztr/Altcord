using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Events.Server;
using Domain.Events.User;
using Domain.Repositories;
using Domain.Utils;

namespace Domain.Services.ServerManagement;

/// <summary>
/// Сервис для управления серверами
/// </summary>
/// <param name="serverRepository">репозиторий для управления серверами</param>
/// <param name="serverMembershipService">сервис для управления членством пользователя на сервере</param>
public class ServerManagementService(
    IServerRepository serverRepository,
    IServerMembershipService serverMembershipService,
    IDomainEventSink domainEventSink
)
{
    /// <summary>
    /// Создание сервера пользователем
    /// </summary>
    /// <param name="user">пользователь</param>
    /// <param name="name">название сервера</param>
    /// <returns>результат создания сервера</returns>
    public Result<Server> CreateServer(User user, string name)
    {
        ArgumentNullException.ThrowIfNull(user);
        var servers = serverRepository.GetAllById(user.Servers)
            .Where(x => Equals(x.Owner, user.Id));
        if (servers.Count() + 1 > 20)
            return Result<Server>.Failure("Пользователь не может создать более 20 серверов.");
        var createServerResult = Server.Create(
            serverRepository.GetNextId(),
            user.Id,
            name);
        if (createServerResult.IsFailure)
            return createServerResult;
        var server = createServerResult.Value;
        var joinServerResult = user.JoinServer(server);
        if (joinServerResult.IsFailure)
            return Result<Server>.Failure(joinServerResult.Error);
        return Result<Server>.Success(server);
    }

    /// <summary>
    /// Удалить сервер пользователем
    /// </summary>
    /// <param name="user"></param>
    /// <param name="server"></param>
    /// <returns>результат удаления сервера</returns>
    public Result RequestDeletingServer(User user, Server server)
    {
        ArgumentNullException.ThrowIfNull(server);
        ArgumentNullException.ThrowIfNull(user);
        if (!Equals(server.Owner, user.Id))
            return Result.Failure("Сервер может удалить только владелец сервера.");
        domainEventSink.Enqueue(new ServerDeletedEvent(server.Id));
        return Result.Success();
    }

    /// <summary>
    /// Присоединиться к серверу по приглашению
    /// </summary>
    /// <param name="link">приглашение на сервер</param>
    /// <param name="user">пользователь переходящий по приглашению</param>
    /// <returns>результат операции</returns>
    public Result JoinByLink(
        Aggregates.InviteLink.InviteLink link,
        User user
    )
    {
        ArgumentNullException.ThrowIfNull(link);
        ArgumentNullException.ThrowIfNull(user);
        if (link.Expired.HasValue && DateTime.UtcNow > link.Expired)
            return Result.Failure("Приглашение истекло.");
        if (serverMembershipService.GetMemberCount(link.ServerId) + 1 > 200000)
            return Result.Failure("Сервер не может иметь более 200000 участников.");
        var server = serverRepository.GetById(link.ServerId);
        var joinServerResult = user.JoinServer(server);
        if (joinServerResult.IsFailure)
            return joinServerResult;
        domainEventSink.Enqueue(
            new UserJoinedServerEvent(
                user.Id,
                server.Id
            )
        );
        return Result.Success();
    }
}
