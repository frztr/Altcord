using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Friends.GetRequests;

public sealed record GetFriendRequestsQuery : IRequest<Result<FriendRequestsDto>>, IAuthenticatedRequest;