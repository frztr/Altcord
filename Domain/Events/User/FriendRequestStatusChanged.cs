using Domain.Aggregates.UserAggregate;

namespace Domain.Events;

public enum FriendRequestStatus
{
    SENT,
    ACCEPTED,
    DECLINED,
    CANCELED
}

public class FriendRequestStatusChanged : IDomainEvent
{
    public UserId From { get; }
    public UserId To { get; }

    public FriendRequestStatus Status { get; }
    public FriendRequestStatusChanged(UserId from, UserId to, FriendRequestStatus status)
    {
        this.From = from;
        this.To = to;
        this.Status = status;
    }
}