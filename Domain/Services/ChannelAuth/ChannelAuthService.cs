using Domain.Aggregates.User;
using Domain.Entities.Channel;
using Domain.Services.ServerAuth;
using Domain.Utils;

namespace Domain.Services.ChannelAuth;

/// <summary>
/// Сервис для авторизации пользователя в канале
/// </summary>
/// <param name="serverAuthService">сервис для авторизации на сервере</param>
public class ChannelAuthService(
    ServerAuthService serverAuthService)
{
    /// <summary>
    /// Авторизация пользователя в канале
    /// </summary>
    /// <param name="ctx">контекст авторизации пользователя в канале</param>
    /// <returns>Список полномочий пользователя в канале</returns>
    public Result<List<ChannelPermission>> Authorize(ChannelAuthContext ctx)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        Channel channel = ctx.Channel;
        User user = ctx.User;
        var serverAuthResult = serverAuthService.Authorize(ctx);
        if (serverAuthResult.IsFailure)
            return Result<List<ChannelPermission>>.Failure(serverAuthResult.Error);

        bool canManageChannels = serverAuthResult.Value.Contains(ServerPermission.MANAGING_CHANNELS);

        if (channel.IsPrivate && !channel.AllowedUsers.Contains(user.Id) && !canManageChannels)
            return Result<List<ChannelPermission>>.Failure(
                $"Пользователь {user.Name} не имеет доступа к данному каналу.");

        List<ChannelPermission> channelPermissions = [ChannelPermission.SENDING_MESSAGES];
        if (canManageChannels)
            channelPermissions.Add(ChannelPermission.MANAGING_MESSAGES);

        return Result<List<ChannelPermission>>.Success(channelPermissions);
    }
}
