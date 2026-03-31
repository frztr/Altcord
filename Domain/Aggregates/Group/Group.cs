using System.Diagnostics;
using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Room;
using Domain.Aggregates.User;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Aggregates.Group;

/// <summary>
/// Группа пользователей. Реализация комнаты для нескольких человек.
/// </summary>
public class Group : Room.Room
{
    /// <summary>
    /// Конструктор группы
    /// </summary>
    /// <param name="id">идентификатор комнаты</param>
    /// <param name="users">список пользователей группы</param>
    /// <param name="activeCallId">активный звонок группы</param>
    private Group(RoomId id, List<UserId> users, CallId? activeCallId) : base(id, users, activeCallId)
    {
    }

    /// <summary>
    /// Создание группы
    /// </summary>
    /// <param name="id">идентификатор</param>
    /// <param name="users">список пользователей</param>
    /// <param name="activeCall">активный звонок</param>
    /// <returns>результат создания группы</returns>
    public static Result<Group> Create(RoomId id, List<UserId> users, CallId? activeCall)
    {
        Result baseValidationResult = ValidateBaseProps(id, users);
        if (baseValidationResult.IsFailure)
            return Result<Group>.Failure(baseValidationResult.Error);
        return Result<Group>.Success(new Group(id, users, activeCall));
    }

    /// <summary>
    /// Добавление пользователя в группу
    /// </summary>
    /// <param name="user">пользователь</param>
    /// <returns>результат добавления</returns>
    public Result AddUser(User.User user)
    {
        Result validationResult = new NotNullSpecification("пользователь").Validate(user);
        if (validationResult.IsFailure)
            return validationResult;
        Debug.Assert(user != null, nameof(user) + " != null");
        if (users.Contains(user.Id))
            return Result.Failure("Пользователь уже находится в данной группе.");
        users.Add(user.Id);
        return Result.Success();
    }

    /// <summary>
    /// Удаление пользователя из группы
    /// </summary>
    /// <param name="user">пользователь</param>
    /// <returns>результат удаления</returns>
    public Result RemoveUser(User.User user)
    {
        Result validationResult = new NotNullSpecification("пользователь").Validate(user);
        if (validationResult.IsFailure)
            return validationResult;
        Debug.Assert(user != null, nameof(user) + " != null");
        if (!users.Contains(user.Id))
            return Result.Failure("Пользователь не находится в данной группе.");
        users.Remove(user.Id);
        return Result.Success();
    }

    public static Result<Group> Rehydrate(
        GroupId id,
        List<UserId> users,
        CallId? activeCall)
    {
        Result baseValidationResult = ValidateBaseProps(id, users);
        if (baseValidationResult.IsFailure)
            return Result<Group>.Failure(baseValidationResult.Error);
        return Result<Group>.Success(new Group(id, users, activeCall));
    }
}
