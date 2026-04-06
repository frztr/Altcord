using Domain.Aggregates.Server;
using Domain.Entities;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Aggregates.User;

/// <summary>
/// Идентификатор <see cref="User"/>
/// </summary>
public class UserId : GuidIdentity
{
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id">идентификатор</param>
    public UserId(Guid id) : base(id)
    {
    }
}

public class User
{
    private readonly List<UserId> friends = new();

    private readonly List<UserId> incomingRequests = new();

    private readonly List<UserId> outcomingRequests = new();

    private readonly List<ServerId> servers = new();

    /// <summary>
    /// Идентификатор пользователя
    /// </summary>
    public UserId Id { get; }

    /// <summary>
    /// Имя пользователя
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Ссылка на аватар пользователя
    /// </summary>
    public string Avatar { get; set; }

    /// <summary>
    /// Список друзей пользователя
    /// </summary>
    public IReadOnlyCollection<UserId> Friends => friends;

    /// <summary>
    /// Список входящих запросов в друзья
    /// </summary>
    public IReadOnlyCollection<UserId> IncomingRequests => incomingRequests;

    /// <summary>
    /// Список исходящих запросов в друзья
    /// </summary>
    public IReadOnlyCollection<UserId> OutcomingRequests => outcomingRequests;

    /// <summary>
    /// Список серверов пользователя
    /// </summary>
    public IReadOnlyCollection<ServerId> Servers => servers;

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id">идентификатор пользователя</param>
    /// <param name="name">имя пользователя</param>
    /// <param name="avatar">ссылка на аватар пользователя</param>
    /// <param name="friends">список друзей пользователя</param>
    /// <param name="incomingRequests">список входящих запросов в друзья</param>
    /// <param name="outcomingRequests">список исходящих запросов в друзья</param>
    /// <param name="servers">список серверов пользователя</param>
    private User(
        UserId id,
        string name,
        string avatar = "",
        List<UserId>? friends = null,
        List<UserId>? incomingRequests = null,
        List<UserId>? outcomingRequests = null,
        List<ServerId>? servers = null
    )
    {
        Id = id;
        Name = name;
        Avatar = avatar;
        if (friends != null)
            this.friends = friends;
        if (incomingRequests != null)
            this.incomingRequests = incomingRequests;
        if (outcomingRequests != null)
            this.outcomingRequests = outcomingRequests;
        if (servers != null)
            this.servers = servers;
    }

    private static Result ValidateName(string name)
    {
        return new NotNullOrWhiteSpaceSpecification("имя пользователя").Validate(name);
    }

    /// <summary>
    /// Создание пользователя
    /// </summary>
    /// <param name="id">идентификатор пользователя</param>
    /// <param name="name">имя пользователя</param>
    /// <param name="avatar">ссылка на аватар пользователя</param>
    /// <param name="friends">список друзей пользователя</param>
    /// <param name="incomingRequests">список входящих запросов в друзья</param>
    /// <param name="outcomingRequests">список исходящих запросов в друзья</param>
    /// <param name="servers">список серверов пользователя</param>
    /// <returns>Результат создания пользователя</returns>
    public static Result<User> Create(UserId id,
        string name,
        string avatar = "",
        List<UserId>? friends = null,
        List<UserId>? incomingRequests = null,
        List<UserId>? outcomingRequests = null,
        List<ServerId>? servers = null)
    {
        var result = new List<Func<Result>>
        {
            () => new NotNullSpecification("идентификатор пользователя").Validate(id),
            () => ValidateName(name)
        }.GetResultOrFirstFailure();

        if (result.IsFailure)
            return Result<User>.Failure(result.Error);
        var user = new User(id, name, avatar, friends, incomingRequests, outcomingRequests, servers);
        return Result<User>.Success(user);
    }

    /// <summary>
    /// Изменить имя пользователя
    /// </summary>
    /// <param name="name">новое имя пользователя</param>
    /// <returns>Результат изменения имени</returns>
    public Result SetName(string name)
    {
        var result = ValidateName(name);
        if (result.IsFailure)
            return result;
        Name = name;
        return Result.Success();
    }

    /// <summary>
    /// Присоединиться к серверу
    /// </summary>
    /// <param name="server">сервер</param>
    /// <returns>Результат операции</returns>
    public Result JoinServer(Server.Server server)
    {
        ArgumentNullException.ThrowIfNull(server);
        if (Servers.Contains(server.Id))
            return Result.Failure("Пользователь уже член сервера.");
        if (Servers.Count + 1 > 200)
            return Result.Failure("Пользователь не может быть участником более 200 серверов.");
        servers.Add(server.Id);
        return Result.Success();
    }

    /// <summary>
    /// Покинуть сервер
    /// </summary>
    /// <param name="server">сервер</param>
    /// <returns>Результат операции</returns>
    public Result LeaveServer(Server.Server server)
    {
        ArgumentNullException.ThrowIfNull(server);
        if (!Servers.Contains(server.Id))
            return Result.Failure("Пользователь не является членом сервера.");
        if (Equals(server.Owner, Id))
            return Result.Failure("Владелец сервера не может покинуть сервер.");
        servers.Remove(server.Id);
        return Result.Success();
    }

    /// <summary>
    /// Добавить пользователя в друзья
    /// </summary>
    /// <param name="user">добавляемый пользователя</param>
    /// <returns>результат добавления в друзья</returns>
    public Result AddFriend(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        var checkFriendsResult = CanAddUser(user);
        if (checkFriendsResult.IsFailure)
            return checkFriendsResult;

        if (!(Friends.Count < 1000))
            return Result.Failure("Друзей не может быть более 1000.");
        friends.Add(user.Id);
        return Result.Success();
    }

    /// <summary>
    /// Удаление пользователя из друзей
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    public Result RemoveFriend(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        if (!Friends.Contains(user.Id))
            return Result.Failure("Пользователь в списке друзей не найден.");
        friends.Remove(user.Id);
        return Result.Success();
    }

    /// <summary>
    /// Проверка можно ли добавить пользователя в друзья
    /// </summary>
    /// <param name="user">пользователь</param>
    /// <returns>Результат операции успешен, если можно. Если нет ошибка.</returns>
    private Result CanAddUser(User user)
    {
        if (Equals(user.Id, Id))
            return Result.Failure("Отправитель заявки и получатель не должны совпадать.");
        if (Friends.Contains(user.Id))
            return Result.Failure("Пользователи уже друзья.");
        return Result.Success();
    }

    /// <summary>
    /// Получить запрос в друзья от пользователя
    /// </summary>
    /// <param name="from">отправитель запроса</param>
    /// <returns>Результат операции</returns>
    public Result ReceiveRequest(User from)
    {
        ArgumentNullException.ThrowIfNull(from);
        var checkFriendsResult = CanAddUser(from);
        if (checkFriendsResult.IsFailure)
            return checkFriendsResult;
        if (IncomingRequests.Contains(from.Id))
            return Result.Failure("Заявка от данного пользователя к текущему существует.");
        if (!(IncomingRequests.Count < 500))
            return Result.Failure("Пользователь не может получать заявки.");
        incomingRequests.Add(from.Id);
        return Result.Success();
    }

    /// <summary>
    /// Отправить запрос пользователю
    /// </summary>
    /// <param name="to">получатель запроса</param>
    /// <returns>Результат операции</returns>
    public Result SendRequest(User to)
    {
        ArgumentNullException.ThrowIfNull(to);
        var checkFriendsResult = CanAddUser(to);
        if (checkFriendsResult.IsFailure)
            return checkFriendsResult;
        if (OutcomingRequests.Contains(to.Id))
            return Result.Failure("Заявка данному пользователю уже отправлена.");
        if (!(OutcomingRequests.Count < 500))
            return Result.Failure("Данный пользователь не может отправлять заявки.");
        outcomingRequests.Add(to.Id);
        return Result.Success();
    }

    /// <summary>
    /// Отклонить входящий запрос
    /// </summary>
    /// <param name="from">отправитель запроса</param>
    /// <returns>Результат операции</returns>
    public Result DeleteIncomingRequest(User from)
    {
        ArgumentNullException.ThrowIfNull(from);
        if (!IncomingRequests.Contains(from.Id))
            return Result.Failure("Заявка от данного пользователя не найдена.");
        incomingRequests.Remove(from.Id);
        return Result.Success();
    }

    /// <summary>
    /// Отменить исходящий запрос
    /// </summary>
    /// <param name="to">получатель запроса</param>
    /// <returns>результат операции</returns>
    public Result DeleteOutcomingRequest(User to)
    {
        ArgumentNullException.ThrowIfNull(to);
        if (!OutcomingRequests.Contains(to.Id))
            return Result.Failure("Заявка к данному пользователю не найдена.");
        outcomingRequests.Remove(to.Id);
        return Result.Success();
    }

    /// <summary>
    /// Убрать сервер из списка пользователя при удалении сервера (в т.ч. для владельца).
    /// </summary>
    public void RemoveServerMembershipForDeletedServer(ServerId serverId) =>
        servers.Remove(serverId);
}
