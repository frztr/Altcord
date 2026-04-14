using System.ComponentModel.DataAnnotations;
using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Chat;
using Domain.Aggregates.User;
using Domain.Specifications;
using Domain.Utils;

namespace Domain.Aggregates.Room;

/// <summary>
/// Комната, в которой её члены могут переписываться и звонить
/// </summary>
public abstract class Room<T> : IRoom
    where T : RoomId
{
    public T Id { get; }
    RoomId IRoom.Id => Id;
    public IChatId ChatId => Id;

    protected List<UserId> users;
    public IReadOnlyCollection<UserId> Users => users;
    public CallId? ActiveCallId { get; set; }

    protected Room(T id, List<UserId> users, CallId? activeCallId)
    {
        Result validationResult = ValidateBaseProps(id, users);
        if (validationResult.IsFailure)
            throw new ValidationException(validationResult.Error);
        Id = id;
        this.users = users;
        ActiveCallId = activeCallId;
    }

    protected static Result ValidateBaseProps(RoomId id, List<UserId> users) => new List<Func<Result>>
    {
        () => new NotNullSpecification("идентификатор комнаты").Validate(id),
        () => new NotEmptyCollectionSpecification("список пользователей").Validate(users)
    }.GetResultOrFirstFailure();

    /// <summary>
    /// Создать звонок в комнате.
    /// </summary>
    /// <returns>звонок</returns>
    public Result<Call> BeginNewCall()
    {
        if (ActiveCallId != null)
            return Result<Call>.Failure("Нельзя создать голосовой звонок. Уже есть активный звонок.");

        Result<Call> callCreateResult =
            Call.Create(new CallId(Guid.NewGuid()), CallStatus.IDLE, this.Id, DateTime.UtcNow, null);
        if (callCreateResult.IsSuccess)
        {
            Call call = callCreateResult.Value;
            Result callBeginResult = call.Begin();
            if (callBeginResult.IsFailure)
                return Result<Call>.Failure(callBeginResult.Error);
            ActiveCallId = call.Id;
            return Result<Call>.Success(call);
        }

        return Result<Call>.Failure(callCreateResult.Error);
    }

    public bool HasMember(User.User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        return users.Contains(user.Id);
    }
}
