using Domain.Aggregates.User;

namespace ApplicationLayer.Auth;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    UserId? UserId { get; }
    UserId GetRequiredUserId();
}