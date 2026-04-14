using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Chat;
using Domain.Aggregates.User;
using Domain.Utils;

namespace Domain.Aggregates.Room;

public interface IRoom : IChat
{
    RoomId Id { get; }

    IReadOnlyCollection<UserId> Users { get; }

    Result<Call> BeginNewCall();

    public CallId? ActiveCallId { get; set; }

    bool HasMember(User.User user);
}
