namespace Domain.Aggregates.UserAggregate;

public class FriendRequest
{
    public UserId From { get; }
    public UserId To { get; }

    public FriendRequest(UserId from, UserId to)
    {
        this.From = from;
        this.To = to;
    }
}