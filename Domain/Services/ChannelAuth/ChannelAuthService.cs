using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Entities.Channel;
using Domain.Repositories;
using Domain.Services.ServerAuth;
using Domain.Utils;

namespace Domain.Services.ChannelAuth;

/// <summary>
/// Сервис для авторизации пользователя в канале
/// </summary>
/// <param name="serverAuthService">сервис для авторизации на сервере</param>
/// <param name="serverRepository">репозиторий для <see cref="Server"/></param>
public class ChannelAuthService(
    ServerAuthService serverAuthService,
    IServerRepository serverRepository
)
{
    /// <summary>
    /// Авторизация пользователя в канале
    /// </summary>
    /// <param name="channel">канал</param>
    /// <param name="user">пользователь</param>
    /// <returns>Список полномочий пользователя в канале</returns>
    public Result<List<ChannelPermission>> Authorize(Channel channel, User user)
    {
        ArgumentNullException.ThrowIfNull(channel);
        ArgumentNullException.ThrowIfNull(user);
        var server = serverRepository.GetById(channel.ServerId);
        var serverAuthResult = serverAuthService.Authorize(server, user);
        if (serverAuthResult.IsFailure)
            return Result<List<ChannelPermission>>.Failure(serverAuthResult.Error);
        if (channel.IsPrivate && !channel.AllowedUsers.Contains(user.Id))
            return Result<List<ChannelPermission>>.Failure(
                $"Пользователь {user.Name} не имеет доступа к данному каналу.");
        return Result<List<ChannelPermission>>.Success(new List<ChannelPermission>
            { ChannelPermission.SENDING_MESSAGES });
    }
}
