using Domain.Aggregates.User;
using Domain.Events.User;
using Domain.Utils;

namespace Domain.Services.Friendship;

/// <summary>
/// Сервис управления заявками в друзья
/// </summary>
public class FriendshipService(IDomainEventSink domainEventSink)
{
    /// <summary>
    /// Принять запрос в друзья
    /// </summary>
    /// <param name="from">отправитель запроса</param>
    /// <param name="to">получатель запроса</param>
    /// <returns>результат операции</returns>
    public Result AcceptRequest(User from, User to)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        var addFriendResult = new List<Func<Result>>
        {
            () => from.AddFriend(to),
            () => to.AddFriend(from),
            () => from.DeleteOutcomingRequest(to),
            () => to.DeleteIncomingRequest(from)
        }.GetResultOrFirstFailure();
        if (addFriendResult.IsFailure)
            return addFriendResult;
        domainEventSink.Enqueue(new FriendRequestStatusChanged(from.Id, to.Id, FriendRequestStatus.ACCEPTED));
        return Result.Success();
    }

    /// <summary>
    /// Отправить запрос в друзья
    /// </summary>
    /// <param name="from">отправитель заявки</param>
    /// <param name="to">получатель заявки</param>
    /// <returns>результат операции</returns>
    public Result SendFriendRequest(User from, User to)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        var sendFriendRequest = new List<Func<Result>>
        {
            () => from.SendRequest(to),
            () => to.ReceiveRequest(from)
        }.GetResultOrFirstFailure();
        if (sendFriendRequest.IsFailure)
            return sendFriendRequest;
        domainEventSink.Enqueue(new FriendRequestStatusChanged(from.Id, to.Id, FriendRequestStatus.SENT));
        return Result.Success();
    }

    /// <summary>
    /// Отклонение запроса в друзья
    /// </summary>
    /// <param name="from">отправитель запроса</param>
    /// <param name="to">получатель запроса</param>
    /// <returns>результат операции</returns>
    public Result DeclineIncomingFriendRequest(User from, User to)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        Result remove = RemovePendingFriendRequest(from, to);
        if (remove.IsFailure)
            return remove;
        domainEventSink.Enqueue(new FriendRequestStatusChanged(from.Id, to.Id, FriendRequestStatus.DECLINED));
        return Result.Success();
    }

    /// <summary>
    /// Отмена запроса в друзья
    /// </summary>
    /// <param name="from">отправитель запроса</param>
    /// <param name="to">получатель запроса</param>
    /// <returns>результат операции</returns>
    public Result CancelOutgoingFriendRequest(User from, User to)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        Result remove = RemovePendingFriendRequest(from, to);
        if (remove.IsFailure)
            return remove;
        domainEventSink.Enqueue(new FriendRequestStatusChanged(from.Id, to.Id, FriendRequestStatus.CANCELLED));
        return Result.Success();
    }

    private Result RemovePendingFriendRequest(User from, User to)
    {
        return new List<Func<Result>>
        {
            () => from.DeleteOutcomingRequest(to),
            () => to.DeleteIncomingRequest(from)
        }.GetResultOrFirstFailure();
    }

    /// <summary>
    /// Удалить пользователей из списка друзей друг друга
    /// </summary>
    /// <param name="user1">пользователь 1</param>
    /// <param name="user2">пользователь 2</param>
    /// <returns>результат операции</returns>
    public Result RemoveFriend(User user1, User user2)
    {
        return new List<Func<Result>>
        {
            () => user1.RemoveFriend(user2),
            () => user2.RemoveFriend(user1)
        }.GetResultOrFirstFailure();
    }
}
