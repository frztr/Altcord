using ApplicationLayer.Auth;
using ApplicationLayer.Users.GetInfo;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Friends.GetRequests;

public class GetFriendRequestsQueryHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository
) : IRequestHandler<GetFriendRequestsQuery, Result<FriendRequestsDto>>
{
    public Task<Result<FriendRequestsDto>> Handle(GetFriendRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        UserId currentId = currentUser.GetRequiredUserId();
        User? user = userRepository.FindById(currentId);
        if (user is null)
            throw new EntityNotFoundException(typeof(User), currentId);
        IEnumerable<UserId> distinctIds = user.IncomingRequests
            .Concat(user.OutcomingRequests)
            .Distinct();
        Dictionary<UserId, User> byId = userRepository.GetAllById(distinctIds).ToDictionary(u => u.Id);
        FriendRequestsDto dto = new(
            ToOrderedDtos(user.IncomingRequests, byId),
            ToOrderedDtos(user.OutcomingRequests, byId));
        return Task.FromResult(Result<FriendRequestsDto>.Success(dto));
    }
    private static List<SimpleUserDto> ToOrderedDtos(
        IEnumerable<UserId> ids,
        IReadOnlyDictionary<UserId, User> byId)
    {
        return ids
            .Select(byId.GetValueOrDefault)
            .Where(u => u is not null)
            .Select(u => new SimpleUserDto(u!.Id.Value, u.Name))
            .OrderBy(d => d.Name)
            .ThenBy(d => d.Id)
            .ToList();
    }
}