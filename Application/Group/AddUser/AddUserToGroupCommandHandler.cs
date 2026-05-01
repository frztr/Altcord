using ApplicationLayer.Auth;
using Domain.Aggregates.Group;
using Domain.Aggregates.Room;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Services.GroupManagement;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Group.AddUser;

public sealed class AddUserToGroupCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IRoomRepository roomRepository,
    GroupManagementService groupManagementService
) : IRequestHandler<AddUserToGroupCommand, Result>
{
    public Task<Result> Handle(AddUserToGroupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        User actor = userRepository.GetById(currentUser.GetRequiredUserId());
        User addedUser = userRepository.GetById(new UserId(request.UserId));
        IRoom room = roomRepository.GetById(new GroupId(request.GroupId));
        if (room is not Domain.Aggregates.Group.Group group)
            throw new EntityNotFoundException(typeof(Domain.Aggregates.Group.Group), new GroupId(request.GroupId));
        Result addResult = groupManagementService.AddUser(new GroupAddUserContext(group, actor, addedUser));
        if (addResult.IsFailure)
            return Task.FromResult(Result.Failure(addResult.Error));
        roomRepository.Save(group);
        return Task.FromResult(Result.Success());
    }
}
