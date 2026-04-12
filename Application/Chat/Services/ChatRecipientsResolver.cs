using ApplicationLayer.Chat.Auth;
using Domain.Aggregates.Chat;
using Domain.Aggregates.Room;
using Domain.Aggregates.User;
using Domain.Entities.Channel;
using Domain.Services;

namespace ApplicationLayer.Chat.Services;

public sealed class ChatRecipientsResolver(
    IChatAuthService chatAuthService,
    IServerMembershipService serverMembershipReadService
) : IChatRecipientsResolver
{
    public async Task<IReadOnlyCollection<UserId>> ResolveRecipients(IChat chat, CancellationToken ct)
    {
        IReadOnlyCollection<UserId> candidates = chat switch
        {
            Room room => room.Users.Distinct().ToList(),
            Channel channel => await ResolveChannelCandidates(channel, ct),
            _ => []
        };
        if (candidates.Count == 0)
            return [];

        return (await Task.WhenAll(
                candidates
                    .Select(async userId => (userId, AuthResult: await chatAuthService.Authorize(chat, userId, ct)))))
            .Where(userAuth => userAuth.AuthResult.IsSuccess)
            .Select(userAuth => userAuth.userId).ToList();
    }

    private async Task<IReadOnlyCollection<UserId>> ResolveChannelCandidates(
        Channel channel,
        CancellationToken ct)
    {
        IReadOnlyList<UserId> memberIds = await serverMembershipReadService.GetMemberUserIdsAsync(channel.ServerId, ct);
        return memberIds.Distinct().ToList();
    }
}