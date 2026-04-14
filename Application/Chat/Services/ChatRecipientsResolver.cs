using System.Runtime.CompilerServices;
using ApplicationLayer.Chat.Auth;
using Domain.Aggregates.Chat;
using Domain.Aggregates.Room;
using Domain.Aggregates.User;
using Domain.Entities.Channel;
using Domain.Repositories;

namespace ApplicationLayer.Chat.Services;

public sealed class ChatRecipientsResolver(
    IChatAuthService chatAuthService,
    IServerMembershipUserIdBatchReader membershipBatchReader
) : IChatRecipientsResolver
{
    private const int ChannelMemberBatchSize = 1000;
    
    public async IAsyncEnumerable<IReadOnlyList<UserId>> EnumerateRecipientBatchesAsync(
        IChat chat,
        [EnumeratorCancellation] CancellationToken ct)
    {
        switch (chat)
        {
            case IRoom room:
            {
                IReadOnlyCollection<UserId> candidates = room.Users.Distinct().ToList();
                if (candidates.Count == 0)
                    yield break;
                IReadOnlyList<UserId> authorized = await AuthorizeBatchAsync(chat, candidates, ct);
                if (authorized.Count > 0)
                    yield return authorized;
                yield break;
            }
            case Channel channel:
            {
                UserId? afterUserId = null;
                while (true)
                {
                    IReadOnlyList<UserId> page = await membershipBatchReader.GetMemberUserIdsPageAsync(
                        channel.ServerId,
                        afterUserId,
                        ChannelMemberBatchSize,
                        ct);
                    if (page.Count == 0)
                        yield break;
                    afterUserId = page.Last();
                    IReadOnlyList<UserId> authorized = await AuthorizeBatchAsync(chat, page, ct);
                    if (authorized.Count > 0)
                        yield return authorized;
                }
                yield break;
            }
            default:
                yield break;
        }
    }
    private async Task<IReadOnlyList<UserId>> AuthorizeBatchAsync(
        IChat chat,
        IReadOnlyCollection<UserId> candidates,
        CancellationToken ct)
    {
        if (candidates.Count == 0)
            return [];
        return (await Task.WhenAll(
                candidates.Select(async userId =>
                    (userId, AuthResult: await chatAuthService.Authorize(chat, userId, ct)))))
            .Where(x => x.AuthResult.IsSuccess)
            .Select(x => x.userId)
            .ToList();
    }
}