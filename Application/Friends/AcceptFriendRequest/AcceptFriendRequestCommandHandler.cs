using ApplicationLayer.Auth;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Services.Friendship;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Friends.AcceptFriendRequest;

public class AcceptFriendRequestCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    FriendshipService friendshipService
) : IRequestHandler<AcceptFriendRequest.AcceptFriendRequestCommand, Result>
{
    public Task<Result> Handle(AcceptFriendRequest.AcceptFriendRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        UserId fromId = new UserId(request.FromUserId);
        UserId toId = currentUser.GetRequiredUserId();
        User? fromUser = userRepository.FindById(fromId);
        if (fromUser is null)
            throw new EntityNotFoundException(typeof(User), fromId);
        User? toUser = userRepository.FindById(toId);
        if (toUser is null)
            throw new EntityNotFoundException(typeof(User), toId);
        Result result = friendshipService.AcceptRequest(fromUser, toUser);
        if (result.IsFailure)
            return Task.FromResult(result);
        userRepository.Save(fromUser);
        userRepository.Save(toUser);
        return Task.FromResult(Result.Success());
    }
}