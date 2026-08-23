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
public class Dialogue : Room<DialogueId>
{
    private Dialogue(DialogueId id, List<UserId> users, CallId? activeCallId)
        : base(id, users, activeCallId)
    {
    }
    /// <summary>
    /// Создание диалога
    /// </summary>
    /// <param name="id">идентификатор диалога</param>
    /// <param name="firstUser">идентификатор первого пользователя диалога</param>
    /// <param name="secondUser">идентификатор второго пользователя диалога</param>
    /// <param name="activeCall">ссылка на активный звонок диалога</param>
    /// <returns>результат создания диалога</returns>
    public static Result<Dialogue> Create(
        DialogueId id,
        UserId firstUser,
        UserId secondUser,
        CallId? activeCall)
    {
        Result validationResult = new List<Func<Result>>
        {
            () => new NotNullSpecification("первый пользователь").Validate(firstUser),
            () => new NotNullSpecification("второй пользователь").Validate(secondUser),
            () => ValidateBaseProps(id, new List<UserId> { firstUser, secondUser })
        }.GetResultOrFirstFailure();
        if (validationResult.IsFailure)
            return Result<Dialogue>.Failure(validationResult.Error);
        Debug.Assert(firstUser != null, nameof(firstUser) + " != null");
        if (firstUser.Equals(secondUser))
            return Result<Dialogue>.Failure("Пользователи диалога не должны совпадать.");
        return Result<Dialogue>.Success(new Dialogue(id, new List<UserId> { firstUser, secondUser }, activeCall));
    }

    /// <summary>
    /// Восстановить созданный диалог
    /// </summary>
    /// <param name="id">идентификатор диалога</param>
    /// <param name="firstUserId">идентификатор первого пользователя диалога</param>
    /// <param name="secondUserId">идентификатор второго пользователя диалога</param>
    /// <param name="activeCall">идентификатор активного звонка диалога</param>
    /// <returns>результат восстановления созданного диалога</returns>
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
