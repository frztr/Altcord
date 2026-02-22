using System.Collections.ObjectModel;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Entities;
using Domain.Entities.Channel;
using Domain.Entities.VoiceChat;
using Domain.Utils;

namespace Domain.Aggregates.VoiceChannel;

/// <summary>
/// Идентификатор голосового канала
/// </summary>
public class VoiceChannelId : AbstractIdentity<Guid>, IVoiceChatId, IChannelId
{
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id">идентификатор</param>
    public VoiceChannelId(Guid id) : base(id)
    {
    }
}

/// <summary>
/// Голосовой канал
/// </summary>
public class VoiceChannel : Channel, IVoiceChat
{
    private readonly VoiceChat voiceChat;
    
    /// <summary>
    /// Идентификатор голосового канала
    /// </summary>
    public VoiceChannelId Id => (VoiceChannelId)ChannelId;

    /// <summary>
    /// Идентификатор голосового чата
    /// </summary>
    public IVoiceChatId VoiceChatId => voiceChat.Id;

    IVoiceChatId IVoiceChat.Id => Id;

    /// <summary>
    /// Активные клиенты голосового канала
    /// </summary>
    public ReadOnlyCollection<VoiceChatClient> Clients => voiceChat.Clients;

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="voiceChat">голосовой чат</param>
    /// <param name="channelId">идентификатор канала</param>
    /// <param name="name">название канала</param>
    /// <param name="serverId">идентификатор сервера</param>
    /// <param name="isPrivate">флаг частного канала</param>
    /// <param name="allowedUsers">разрешённые пользователи в канале</param>
    private VoiceChannel(VoiceChat voiceChat, IChannelId channelId, string name, ServerId serverId,
        bool isPrivate = false, List<UserId>? allowedUsers = null) : base(channelId, name, serverId, isPrivate,
        allowedUsers)
    {
        this.voiceChat = voiceChat;
    }

    /// <summary>
    /// Подключиться к голосовому каналу
    /// </summary>
    /// <param name="client">клиент пользователя</param>
    /// <returns>результат операции</returns>
    /// TODO: Проверить наличия пользователя, если канал частный
    public Result Connect(Client.Client client)
    {
        return voiceChat.Connect(client);
    }

    /// <summary>
    /// Отключиться от голосового канала
    /// </summary>
    /// <param name="client">клиент пользователя</param>
    /// <returns>результат операции</returns>
    public Result Disconnect(Client.Client client)
    {
        return voiceChat.Disconnect(client);
    }

    /// <summary>
    /// Создание голосового канала
    /// </summary>
    /// <param name="id">идентификатор канала</param>
    /// <param name="name">название канала</param>
    /// <param name="serverId">идентификатор сервера</param>
    /// <param name="isPrivate">флаг частного канала</param>
    /// <param name="allowedUsers">список допустимых пользователей</param>
    /// <param name="activeClients">список активных клиентов</param>
    /// <returns>результат создания канала</returns>
    public static Result<VoiceChannel> Create(
        VoiceChannelId id,
        string name,
        ServerId serverId,
        bool isPrivate = false,
        List<UserId>? allowedUsers = null,
        List<Client.Client>? activeClients = null
    )
    {
        var baseValidation = ValidateBaseProps(id, serverId, name);
        if (baseValidation.IsFailure)
            return Result<VoiceChannel>.Failure(baseValidation.Error);
        var voiceChatCreateResult = VoiceChat.Create(
            id,
            activeClients
        );
        if (voiceChatCreateResult.IsFailure)
            return Result<VoiceChannel>.Failure(voiceChatCreateResult.Error);
        var voiceChannel =
            new VoiceChannel(voiceChatCreateResult.Value, id, name, serverId, isPrivate, allowedUsers);
        return Result<VoiceChannel>.Success(voiceChannel);
    }
}