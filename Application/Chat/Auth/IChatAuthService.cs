using Domain.Aggregates.Chat;
using Domain.Aggregates.User;
using Domain.Utils;

namespace ApplicationLayer.Chat.Auth;

public interface IChatAuthService
{
    Task<Result> Authorize(IChat chat, UserId actorId, CancellationToken ct);
}