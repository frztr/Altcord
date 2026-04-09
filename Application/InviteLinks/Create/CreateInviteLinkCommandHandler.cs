using ApplicationLayer.Auth;
using Domain.Aggregates.InviteLink;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Services.InviteLink;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.InviteLinks.Create;

public sealed class CreateInviteLinkCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IServerRepository serverRepository,
    IInviteLinkRepository inviteLinkRepository,
    InviteLinkService inviteLinkService
) : IRequestHandler<CreateInviteLinkCommand, Result<CreatedInviteLinkDto>>
{
    public Task<Result<CreatedInviteLinkDto>> Handle(
        CreateInviteLinkCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        UserId actorId = currentUser.GetRequiredUserId();
        User? actor = userRepository.FindById(actorId);
        if (actor is null)
            throw new EntityNotFoundException(typeof(User), actorId);
        Domain.Aggregates.Server.Server server = serverRepository.GetById(new ServerId(request.ServerId));
        InviteLinkId inviteId = inviteLinkRepository.GetNextId();
        Result<InviteLink> createResult = inviteLinkService.CreateInviteLink(
            inviteId,
            server,
            actor,
            request.Expired
        );
        if (createResult.IsFailure)
            return Task.FromResult(Result<CreatedInviteLinkDto>.Failure(createResult.Error));
        InviteLink invite = createResult.Value;
        inviteLinkRepository.Add(invite);
        return Task.FromResult(Result<CreatedInviteLinkDto>.Success(
            new CreatedInviteLinkDto(
                invite.Id.Value,
                invite.ServerId.Value,
                invite.Expired
            )));
    }
}