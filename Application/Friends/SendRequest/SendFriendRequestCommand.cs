using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Friends.SendRequest;

public sealed record SendFriendRequestCommand(Guid ToUserId) : IRequest<Result>, IAuthenticatedRequest;