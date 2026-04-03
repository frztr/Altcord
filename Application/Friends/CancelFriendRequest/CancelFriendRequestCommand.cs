using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Friends.CancelFriendRequest;

public record CancelFriendRequestCommand(Guid ToUserId) : IRequest<Result>, IAuthenticatedRequest;