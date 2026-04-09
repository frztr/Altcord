using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.InviteLinks.Create;

public sealed record CreateInviteLinkCommand(
    Guid ServerId,
    DateTime? Expired
) : IRequest<Result<CreatedInviteLinkDto>>, IAuthenticatedRequest;