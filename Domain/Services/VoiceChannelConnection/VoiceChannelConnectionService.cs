using Domain.Aggregates.User;
using Domain.Repositories;
using Domain.Services.ChannelAuth;
using Domain.Utils;

namespace Domain.Services.VoiceChannelConnection;

/// <summary>
/// Сервис подключения к голосовому каналу
/// </summary>
/// <param name="userRepository">репозиторий для <see cref="User"/></param>
/// <param name="channelAuthService">сервис для авторизации пользователя в канале</param>
/// <param name="voiceChatConnectionService">сервис для авторизации пользователя в голосовом чате</param>
public class VoiceChannelConnectionService(
    IUserRepository userRepository,
    ChannelAuthService channelAuthService,
    VoiceChatConnection.VoiceChatConnectionService voiceChatConnectionService
)
{
    /// <summary>
    /// Подключить клиента пользователя к голосовому каналу
    /// </summary>
    /// <param name="connectionContext">контекст подключения пользователя к голосовому каналу</param>
    /// <returns>результат выполнения операции</returns>
    public Result Connect(VoiceChannelConnectionContext connectionContext)
    {
        ArgumentNullException.ThrowIfNull(connectionContext);
        var user = userRepository.GetById(connectionContext.Client.UserId);
        var channelPermissionAuth =
            channelAuthService.Authorize(new ChannelAuthContext(
                user,
                connectionContext.Server,
                connectionContext.VoiceChannel)
            );
        if (channelPermissionAuth.IsFailure)
            return Result.Failure(channelPermissionAuth.Error);
        return voiceChatConnectionService.Connect(connectionContext);
    }

    /// <summary>
    /// Отключить клиента пользователя от голосового канала
    /// </summary>
    /// <param name="disconnectionContext">контекст отключения от голосового канала</param>
    /// <returns>результат выполнения операции</returns>
    public Result Disconnect(VoiceChannelDisconnectionContext disconnectionContext)
    {
        ArgumentNullException.ThrowIfNull(disconnectionContext);
        var user = userRepository.GetById(disconnectionContext.Client.UserId);
        var channelPermissionAuth = channelAuthService.Authorize(new ChannelAuthContext(
            user,
            disconnectionContext.Server,
            disconnectionContext.VoiceChannel));
        if (channelPermissionAuth.IsFailure)
            return Result.Failure(channelPermissionAuth.Error);
        return voiceChatConnectionService.Disconnect(disconnectionContext);
    }
}
