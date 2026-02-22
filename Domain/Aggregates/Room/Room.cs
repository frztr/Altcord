using System.ComponentModel.DataAnnotations;
using Domain.Aggregates.Call;
using Domain.Aggregates.User;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Aggregates.Room;

/// <summary>
/// Комната, в которой её члены могут переписываться и звонить
/// </summary>
public abstract class Room
{
    /// <summary>
    /// Идентификатор комнаты
    /// </summary>
    public RoomId Id { get; }

    /// <summary>
    /// Список пользователей комнаты
    /// </summary>
    protected List<UserId> users;

    /// <summary>
    /// Список пользователей комнаты
    /// </summary>
    public IReadOnlyCollection<UserId> Users => this.Users;

    /// <summary>
    /// Идентификатор активного звонка комнаты
    /// </summary>
    public CallId? ActiveCall { get; set; }

    /// <summary>
    /// Конструктор комнаты
    /// </summary>
    /// <param name="id">идентификатор комнаты</param>
    /// <param name="users">список идентификаторов пользователей</param>
    /// <param name="activeCall">идентификатор активного звонка</param>
    protected Room(RoomId id, List<UserId> users, CallId activeCall)
    {
        Result validationResult = ValidateBaseProps(id, users);
        if (validationResult.IsFailure)
            throw new ValidationException(validationResult.Error);
        Id = id;
        this.users = users;
        ActiveCall = activeCall;
    }

    /// <summary>
    /// Валидация базовых свойств
    /// </summary>
    /// <param name="id">идентификатор комнаты</param>
    /// <returns>результат валидации</returns>
    protected static Result ValidateBaseProps(RoomId id, List<UserId> users)
    {
        Result validationResult = new List<Func<Result>>()
        {
            () => new NotNullValueSpecification("идентификатор комнаты").validate(id),
            () => new NotEmptyCollectionSpecification("список пользователей").validate(users)
        }.GetResultOrFirstFailure();
        if (validationResult.IsFailure)
            return Result.Failure(validationResult.Error);
        return Result.Success();
    }

    /// <summary>
    /// Создать звонок в комнате.
    /// </summary>
    /// <returns>звонок</returns>
    public Result<Call.Call> CreateCall()
    {
        if (ActiveCall != null)
            return Result<Call.Call>.Failure("Нельзя создать голосовой звонок. Уже есть активный звонок.");

        Result<Call.Call> callCreateResult =
            Call.Call.Create(new CallId(Guid.NewGuid()), CallStatus.IDLE, this.Id, DateTime.Now, null);
        if (callCreateResult.IsSuccess)
            ActiveCall = callCreateResult.Value.Id;
        return callCreateResult;
    }
}
