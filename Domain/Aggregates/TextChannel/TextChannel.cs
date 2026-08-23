using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Entities;
using Domain.Entities.Channel;
using Domain.Utils;

namespace Domain.Aggregates.TextChannel;

/// <summary>
/// Идентификатор текстового канала
/// </summary>
public class TextChannelId : GuidIdentity, IChannelId
{
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id">идентификатор</param>
    public TextChannelId(Guid id) : base(id)
    {
    }
}

/// <summary>
/// Текстовый канал
/// </summary>
public class TextChannel : Channel
{
    /// <summary>
    /// Конструктор текстового канала
    /// </summary>
    /// <param name="channelId">идентификатор канала</param>
    /// <param name="name">название текстового канала</param>
    /// <param name="serverId">идентификатор сервера</param>
    /// <param name="isPrivate">флаг частного канала</param>
    /// <param name="allowedUsers">список идентификаторов допущенных пользователей</param>
    private TextChannel(IChannelId channelId, string name, ServerId serverId, bool isPrivate = false,
        List<UserId>? allowedUsers = null) : base(channelId, name, serverId, isPrivate, allowedUsers)
    {
    }

    /// <summary>
    /// Идентификатор текстового канала
    /// </summary>
    public TextChannelId Id => (TextChannelId)ChannelId;

    /// <summary>
    /// Создание текстового канала
    /// </summary>
    /// <param name="id">идентификатор канала</param>
    /// <param name="name">название текстового канала</param>
    /// <param name="serverId">идентификатор сервера</param>
    /// <param name="isPrivate">флаг частного канала</param>
    /// <param name="allowedUsers">список идентификаторов допущенных пользователей</param>
    /// <returns>результат создания текстового канала</returns>
    public static Result<TextChannel> Create(
        TextChannelId id,
        string name,
        ServerId serverId,
        bool isPrivate = false,
        List<UserId>? allowedUsers = null)
    {
        var baseValidation = ValidateBaseProps(id, serverId, name);
        if (baseValidation.IsFailure)
            return Result<TextChannel>.Failure(baseValidation.Error);
        var textChannel = new TextChannel(id, name, serverId, isPrivate, allowedUsers);
        return Result<TextChannel>.Success(textChannel);
    }
}
