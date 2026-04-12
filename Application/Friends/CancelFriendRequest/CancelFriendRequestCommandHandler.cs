using ApplicationLayer.Auth;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Services.Friendship;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Friends.CancelFriendRequest;

public class CancelFriendRequestCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    FriendshipService friendshipService
) : IRequestHandler<CancelFriendRequestCommand, Result>
{
    public Task<Result> Handle(CancelFriendRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        UserId fromId = currentUser.GetRequiredUserId();
        UserId toId = new UserId(request.ToUserId);
        User? fromUser = userRepository.FindById(fromId);
        if (fromUser is null)
            throw new EntityNotFoundException(typeof(User), fromId);
        User? toUser = userRepository.FindById(toId);
        if (toUser is null)
            throw new EntityNotFoundException(typeof(User), toId);
        Result result = friendshipService.CancelOutgoingFriendRequest(fromUser, toUser);
        if (result.IsFailure)
            return Task.FromResult(result);
        userRepository.Save(fromUser);
        userRepository.Save(toUser);
        return Task.FromResult(Result.Success());
    }
}