using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Friends.RemoveFriend;

public sealed record RemoveFriendCommand(Guid OtherUserId) : IRequest<Result>, IAuthenticatedRequest;
