using Domain.Aggregates.Chat;
using Domain.Aggregates.User;

namespace ApplicationLayer.Chat.Services;

public interface IChatRecipientsResolver
{
    Task<IReadOnlyCollection<UserId>> ResolveRecipients(IChat chat, CancellationToken ct);
}