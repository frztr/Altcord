using Domain.Aggregates.Chat;
using Domain.Aggregates.User;

namespace ApplicationLayer.Chat.Services;

public interface IChatRecipientsResolver
{
    IAsyncEnumerable<IReadOnlyList<UserId>> EnumerateRecipientBatchesAsync(IChat chat, CancellationToken ct);
}