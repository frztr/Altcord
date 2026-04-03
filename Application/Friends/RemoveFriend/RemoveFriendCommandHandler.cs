using ApplicationLayer.Auth;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Services.Friendship;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Friends.RemoveFriend;

public class RemoveFriendCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    FriendshipService friendshipService
) : IRequestHandler<RemoveFriendCommand, Result>
{
    public Task<Result> Handle(RemoveFriendCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        UserId currentId = currentUser.GetRequiredUserId();
        UserId otherId = new UserId(request.OtherUserId);
        User? currentUserEntity = userRepository.FindById(currentId);
        if (currentUserEntity is null)
            throw new EntityNotFoundException(typeof(User), currentId);
        User? otherUser = userRepository.FindById(otherId);
        if (otherUser is null)
            throw new EntityNotFoundException(typeof(User), otherId);
        Result result = friendshipService.RemoveFriend(currentUserEntity, otherUser);
        if (result.IsFailure)
            return Task.FromResult(result);
        userRepository.Save(currentUserEntity);
        userRepository.Save(otherUser);
        return Task.FromResult(Result.Success());
    }
}