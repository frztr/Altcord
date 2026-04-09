using ApplicationLayer.Auth;
using Domain.Aggregates.InviteLink;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Services.ServerManagement;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Server.JoinByLink;

public sealed class JoinServerByLinkCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IInviteLinkRepository inviteLinkRepository,
    ServerManagementService serverManagementService
) : IRequestHandler<JoinServerByLinkCommand, Result>
{
    public Task<Result> Handle(JoinServerByLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        UserId actorId = currentUser.GetRequiredUserId();
        User? actor = userRepository.FindById(actorId);
        if (actor is null)
            throw new EntityNotFoundException(typeof(User), actorId);
        InviteLink inviteLink = inviteLinkRepository.GetById(new InviteLinkId(request.InviteLinkId));
        Result joinResult = serverManagementService.JoinByLink(inviteLink, actor);
        if (joinResult.IsFailure)
            return Task.FromResult(Result.Failure(joinResult.Error));
        userRepository.Save(actor);
        return Task.FromResult(Result.Success());
    }
}