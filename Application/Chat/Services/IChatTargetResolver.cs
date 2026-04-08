using Domain.Aggregates.Chat;
using Domain.Aggregates.User;
using Domain.Utils;

namespace ApplicationLayer.Chat.Services;

public interface IChatTargetResolver
{
    Task<Result<IChat>> Resolve(
        User actor,
        Guid chatIdOrUserId,
        bool createDialogueIfMissing,
        CancellationToken ct);
}