using ApplicationLayer.Common;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Friends.AcceptFriendRequestCommand;

public sealed record AcceptFriendRequestCommand(Guid FromUserId) : IRequest<Result>, IAuthenticatedRequest;
