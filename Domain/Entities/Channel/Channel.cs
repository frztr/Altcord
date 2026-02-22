using Domain.Aggregates.Chat;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Entities.Channel;

/// <summary>
/// Идентификатор канала
/// </summary>
public interface IChannelId : IChatId
{
}

/// <summary>
/// Канал
/// </summary>
public abstract class Channel : IChat
{
    private readonly List<UserId> allowedUsers = [];

    /// <summary>
    /// Идентификатор канала
    /// </summary>
    protected IChannelId ChannelId { get; }

    /// <summary>
    /// Название канала
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Идентификатор сервера
    /// </summary>
    public ServerId ServerId { get; }

    /// <summary>
    /// Разрешенные пользователи в канале
    /// </summary>
    public IReadOnlyList<UserId> AllowedUsers => allowedUsers.AsReadOnly();

    /// <summary>
    /// Флаг частного канала
    /// </summary>
    public bool IsPrivate { get; }

    /// <summary>
    /// Идентификатор чата
    /// </summary>
    public IChatId ChatId => ChannelId;

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="channelId">идентификатор канала</param>
    /// <param name="name">название канала</param>
    /// <param name="serverId">идентификатор сервера</param>
    /// <param name="isPrivate">флаг частного канала</param>
    /// <param name="allowedUsers">допущенные в частный канал пользователи</param>
    protected Channel(
        IChannelId channelId,
        string name,
        ServerId serverId,
        bool isPrivate = false,
        List<UserId>? allowedUsers = null)
    {
        Name = name;
        ServerId = serverId;
        ChannelId = channelId;
        IsPrivate = isPrivate;
        if (allowedUsers != null) this.allowedUsers = allowedUsers;
    }

    /// <summary>
    /// Валидация общих для всех каналов свойств
    /// </summary>
    /// <param name="id">идентификатор канала</param>
    /// <param name="serverId">идентификатор сервера</param>
    /// <param name="name">название сервера</param>
    /// <returns>Результат валидации</returns>
    protected static Result ValidateBaseProps(IChannelId id, ServerId serverId, string name)
    {
        return new List<Func<Result>>
        {
            () => new NotNullValueSpecification("идентификатор канала").validate(id),
            () => new NotNullValueSpecification("идентификатор сервера").validate(serverId),
            () => ValidateName(name)
        }.GetResultOrFirstFailure();
    }

    /// <summary>
    /// Валидация имени канала
    /// </summary>
    /// <param name="name">название канала</param>
    /// <returns>Результат валидации</returns>
    private static Result ValidateName(string name)
    {
        return new NotNullValueSpecification("имя канала").validate(name);
    }

    /// <summary>
    /// Изменить имя канала
    /// </summary>
    /// <param name="name">новое название канала</param>
    /// <returns>Результат операции</returns>
    public Result SetName(string name)
    {
        var result = ValidateName(name);
        if (result.IsFailure)
            return result;
        Name = name;
        return Result.Success();
    }

    /// <summary>
    /// Валидация доступности редактирования списка допущенных пользователей
    /// </summary>
    /// <returns>результат валидации</returns>
    private Result ValidateMembersEditing()
    {
        return !IsPrivate
            ? Result.Failure("Редактирование пользователей доступно лишь в частном канале.")
            : Result.Success();
    }

    /// <summary>
    /// Добавить пользователя частного канала
    /// </summary>
    /// <param name="user">пользователь</param>
    /// <returns>результат операции</returns>
    public Result AddMember(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        var membersEditingResult = ValidateMembersEditing();
        if (membersEditingResult.IsFailure)
            return membersEditingResult;
        if (allowedUsers.Contains(user.Id))
            return Result.Failure("Пользователь уже находится в данном канале.");
        allowedUsers.Add(user.Id);
        return Result.Success();
    }

    /// <summary>
    /// Удалить пользователя из частного канала
    /// </summary>
    /// <param name="user">пользователь канала</param>
    /// <returns>результат операции</returns>
    public Result RemoveMember(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        var membersEditingResult = ValidateMembersEditing();
        if (membersEditingResult.IsFailure)
            return membersEditingResult;
        if (!allowedUsers.Contains(user.Id))
            return Result.Failure("Пользователя нет в данном канале.");
        allowedUsers.Remove(user.Id);
        return Result.Success();
    }
}
