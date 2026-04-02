using ApplicationLayer.Common;
using ApplicationLayer.Users.GetInfo;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Users.Search;

public class SearchUsersQueryHandler(
    IUserSearchReadService userSearchReadService
) : IRequestHandler<SearchUsersQuery, Result<ResultSet<SimpleUserDto>>>
{
    private const int MaxTake = 100;
    
    public async Task<Result<ResultSet<SimpleUserDto>>> Handle(
        SearchUsersQuery request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        string username = request.Username?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(username))
            return Result<ResultSet<SimpleUserDto>>.Failure("Username is required.");
        if (request.Skip < 0)
            return Result<ResultSet<SimpleUserDto>>.Failure("Skip must be greater than or equal to 0.");
        if (request.Take <= 0 || request.Take > MaxTake)
            return Result<ResultSet<SimpleUserDto>>.Failure($"Take must be in range 1..{MaxTake}.");
        ResultSet<SimpleUserDto> result =
            await userSearchReadService.FindByUsername(username, request.Skip, request.Take);
        return Result<ResultSet<SimpleUserDto>>.Success(result);
    }
}