using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Events.Server;
using Domain.Events.User;
using Domain.Repositories;
using Domain.Services.ChannelManagement;
using Domain.Services.VoiceChannelConnection;
using Domain.Utils;

namespace Domain.Services.ServerManagement;

/// <summary>
/// Сервис для управления серверами
/// </summary>
/// <param name="serverRepository">репозиторий для управления серверами</param>
/// <param name="serverMembershipService">сервис для управления членством пользователя на сервере</param>
/// <param name="channelManagementService"><see cref="ChannelManagementService"/></param>
/// <param name="voiceChannelConnectionService"><see cref="VoiceChannelConnectionService"/></param>
/// <param name="domainEventSink"><see cref="IDomainEventSink"/></param>
public class ServerManagementService(
    IServerRepository serverRepository,
    IServerMembershipService serverMembershipService,
    ChannelManagementService channelManagementService,
    VoiceChannelConnectionService voiceChannelConnectionService,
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
    /// <param name="user">пользователь выполняющий операцию</param>
    /// <param name="ctx">контекст удаления сервера</param>
    /// <returns>результат удаления сервера</returns>
    public Result<DeleteServerResult> DeleteServer(User user, DeleteServerContext ctx)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        ArgumentNullException.ThrowIfNull(user);
        if (!Equals(ctx.Server.Owner, user.Id))
            return Result<DeleteServerResult>.Failure("Сервер может удалить только владелец сервера.");

        List<Client> disconnectedClients = new List<Client>();

        foreach (var channel in ctx.VoiceChannels)
        {
            HashSet<ClientId> clientIdsInChannel = channel.Clients.Select(x => x.ClientId).ToHashSet();
            List<Client> clientsForChannel = ctx.ActiveClients
                .Where(client => clientIdsInChannel.Contains(client.Id))
                .ToList();
            Result<DeleteVoiceChannelResult> deleteVoiceChannelResult = channelManagementService.DeleteVoiceChannel(
                new DeleteVoiceChannelContext(ctx.Server, channel, user, clientsForChannel)
            );
            if (deleteVoiceChannelResult.IsFailure)
                return Result<DeleteServerResult>.Failure(deleteVoiceChannelResult.Error);
            disconnectedClients.AddRange(
                deleteVoiceChannelResult.Value.DisconnectedClients);
        }

        foreach (var channel in ctx.TextChannels)
        {
            Result deleteTextChannelResult = channelManagementService.DeleteTextChannel(
                new DeleteTextChannelContext(ctx.Server, channel, user)
            );
            if (deleteTextChannelResult.IsFailure)
                return Result<DeleteServerResult>.Failure(deleteTextChannelResult.Error);
        }

        domainEventSink.Enqueue(new ServerDeletedEvent(ctx.Server.Id));
        return Result<DeleteServerResult>.Success(new DeleteServerResult(ctx.Server, ctx.VoiceChannels.ToList(),
            ctx.TextChannels.ToList(), disconnectedClients));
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

    /// <summary>
    /// Выполнить выход с сервера для пользователя
    /// </summary>
    /// <param name="ctx"><see cref="ServerLeaveContext"/></param>
    /// <returns><see cref="LeaveServerResult"/></returns>
    public Result<LeaveServerResult> LeaveServer(ServerLeaveContext ctx)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        Result leaveResult = ctx.LeavingUser.LeaveServer(ctx.Server);
        if (leaveResult.IsFailure)
            return Result<LeaveServerResult>.Failure(leaveResult.Error);
        List<Client> disconnectedClients = [];
        foreach (VoiceChannel channel in ctx.VoiceChannels)
        {
            HashSet<ClientId> clientIdsInChannel = channel.Clients
                .Select(x => x.ClientId)
                .ToHashSet();
            List<Client> clientsInChannel = ctx.ActiveClients
                .Where(c => clientIdsInChannel.Contains(c.Id))
                .ToList();
            foreach (Client client in clientsInChannel)
            {
                Result disconnectResult = voiceChannelConnectionService.Disconnect(
                    new VoiceChannelDisconnectionContext(ctx.Server, channel, client));
                if (disconnectResult.IsFailure)
                    return Result<LeaveServerResult>.Failure(disconnectResult.Error);
                disconnectedClients.Add(client);
            }
        }

        domainEventSink.Enqueue(new UserLeftServerEvent(ctx.LeavingUser.Id, ctx.Server.Id));
        return Result<LeaveServerResult>.Success(
            new LeaveServerResult(ctx.LeavingUser, ctx.Server, disconnectedClients));
    }
}
