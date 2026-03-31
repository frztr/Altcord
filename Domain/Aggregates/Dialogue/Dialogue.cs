using System.Diagnostics;
using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Room;
using Domain.Aggregates.User;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Aggregates.Dialogue;

/// <summary>
/// Диалог. Реализация комнаты для двух человек.
/// </summary>
public class Dialogue : Room.Room
{
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="id">идентификатор пользователя</param>
    /// <param name="users">список пользователей</param>
    /// <param name="activeCallId">активный звонок диалога</param>
    protected Dialogue(RoomId id, List<UserId> users, CallId? activeCallId) : base(id, users, activeCallId)
    {
    }

    /// <summary>
    /// Создание диалога
    /// </summary>
    /// <param name="id">идентификатор диалога</param>
    /// <param name="firstUser">первый пользователь</param>
    /// <param name="secondUser">второй пользователь</param>
    /// <param name="activeCall">активный звонок в диалоге</param>
    /// <returns>результат создания диалога</returns>
    public static Result<Dialogue> Create(RoomId id, User.User firstUser, User.User secondUser, CallId? activeCall)
    {
        Result validationResult = new List<Func<Result>>()
        {
            () => new NotNullSpecification("первый пользователь").Validate(firstUser),
            () => new NotNullSpecification("второй пользователь").Validate(secondUser),
            () => ValidateBaseProps(id, new List<UserId>() { firstUser.Id, secondUser.Id })
        }.GetResultOrFirstFailure();
        if (validationResult.IsFailure)
            return Result<Dialogue>.Failure(validationResult.Error);
        Debug.Assert(firstUser != null, nameof(firstUser) + " != null");
        Debug.Assert(secondUser != null, nameof(secondUser) + " != null");
        return Result<Dialogue>.Success(new Dialogue(id, new List<UserId>() { firstUser.Id, secondUser.Id }, activeCall));
    }

    public static Result<Dialogue> Rehydrate(
        DialogueId id,
        UserId firstUserId,
        UserId secondUserId,
        CallId? activeCall)
    {
        ArgumentNullException.ThrowIfNull(id);
        ArgumentNullException.ThrowIfNull(firstUserId);
        ArgumentNullException.ThrowIfNull(secondUserId);

        Result validationResult = new List<Func<Result>>()
        {
            () => new NotNullSpecification("первый пользователь").Validate(firstUserId),
            () => new NotNullSpecification("второй пользователь").Validate(secondUserId),
            () => ValidateBaseProps(id, new List<UserId> { firstUserId, secondUserId })
        }.GetResultOrFirstFailure();
        if (validationResult.IsFailure)
            return Result<Dialogue>.Failure(validationResult.Error);
        if (firstUserId.Equals(secondUserId))
            return Result<Dialogue>.Failure("Пользователи диалога не должны совпадать.");
        return Result<Dialogue>.Success(
            new Dialogue(id, new List<UserId> { firstUserId, secondUserId }, activeCall)
        );
    }
}
