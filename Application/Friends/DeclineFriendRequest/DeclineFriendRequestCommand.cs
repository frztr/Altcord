using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Friends.DeclineFriendRequest;

public sealed record DeclineFriendRequestCommand(Guid FromUserId) : IRequest<Result>, IAuthenticatedRequest;