using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Server.JoinByLink;

public sealed record JoinServerByLinkCommand(Guid InviteLinkId) : IRequest<Result>, IAuthenticatedRequest;