using ApplicationLayer.Auth;
using ApplicationLayer.Common;
using ApplicationLayer.DTO;
using ApplicationLayer.Users.GetInfo;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Friends.Get;

public class GetFriendsQueryHandler(
    ICurrentUser currentUser,
    IUserFriendReadService userFriendReadService
) : IRequestHandler<GetFriendsQuery, Result<ResultSet<SimpleUserDto>>>
{
    private const int MaxTake = 100;

    public async Task<Result<ResultSet<SimpleUserDto>>> Handle(GetFriendsQuery request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.Skip < 0)
            return Result<ResultSet<SimpleUserDto>>.Failure("Skip must be greater than or equal to 0.");
        if (request.Take <= 0 || request.Take > MaxTake)
            return Result<ResultSet<SimpleUserDto>>.Failure($"Take must be in range 1..{MaxTake}.");

        ResultSet<SimpleUserDto> result =
            await userFriendReadService.GetUserFriends(currentUser.GetRequiredUserId(), request.Skip, request.Take);

        return Result<ResultSet<SimpleUserDto>>.Success(result);
    }
}