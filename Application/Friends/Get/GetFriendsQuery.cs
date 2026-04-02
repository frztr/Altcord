using ApplicationLayer.Common;
using ApplicationLayer.Users.GetInfo;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Friends.Get;

public record GetFriendsQuery(int Skip = 0, int Take = 100)
    : IRequest<Result<ResultSet<SimpleUserDto>>>, IAuthenticatedRequest;