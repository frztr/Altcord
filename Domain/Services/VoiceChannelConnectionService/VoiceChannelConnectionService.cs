using Domain.Aggregates.Client;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Repositories;
using Domain.Services.ChannelAuth;
using Domain.Utils;

namespace Domain.Services.VoiceChannelConnectionService;

/// <summary>
/// Сервис подключения к голосовому каналу
/// </summary>
/// <param name="userRepository">репозиторий для <see cref="User"/></param>
/// <param name="channelAuthService">сервис для авторизации пользователя в канале</param>
/// <param name="voiceChatConnectionService">сервис для авторизации пользователя в голосовом чате</param>
public class VoiceChannelConnectionService(
    IUserRepository userRepository,
    ChannelAuthService channelAuthService,
    VoiceChatConnectionService.VoiceChatConnectionService voiceChatConnectionService
)
{
    /// <summary>
    /// Подключить клиента пользователя к голосовому каналу
    /// </summary>
    /// <param name="voiceChannel">голосовой канал</param>
    /// <param name="client">клиент</param>
    /// <returns>результат выполнения операции</returns>
    public Result Connect(VoiceChannel voiceChannel, Client client)
    {
        ArgumentNullException.ThrowIfNull(client);
        var user = userRepository.GetById(client.UserId);
        var channelPermissionAuth = channelAuthService.Authorize(voiceChannel, user);
        if (channelPermissionAuth.IsFailure)
            return Result.Failure(channelPermissionAuth.Error);
        return voiceChatConnectionService.Connect(voiceChannel, client);
    }

    /// <summary>
    /// Отключить клиента пользователя от голосового канала
    /// </summary>
    /// <param name="voiceChannel">голосовой канал</param>
    /// <param name="client">клиент</param>
    /// <returns>результат выполнения операции</returns>
    public Result Disconnect(VoiceChannel voiceChannel, Client client)
    {
        ArgumentNullException.ThrowIfNull(client);
        var user = userRepository.GetById(client.UserId);
        var channelPermissionAuth = channelAuthService.Authorize(voiceChannel, user);
        if (channelPermissionAuth.IsFailure)
            return Result.Failure(channelPermissionAuth.Error);
        return voiceChatConnectionService.Disconnect(voiceChannel, client);
    }
}
