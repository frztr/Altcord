using ApplicationLayer.Auth;
using Domain.Aggregates.Group;
using Domain.Aggregates.Room;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Services.GroupManagement;
using Domain.Services.RoomCalling;
using Domain.Utils;
using MediatR;

namespace ApplicationLayer.Group.Leave;

public sealed class LeaveGroupCommandHandler(
    ICurrentUser currentUser,
    IUserRepository userRepository,
    IRoomRepository roomRepository,
    ICallRepository callRepository,
    IClientRepository clientRepository,
    GroupManagementService groupManagementService,
    RoomDisconnectionContextFactory roomDisconnectionContextFactory
) : IRequestHandler<LeaveGroupCommand, Result>
{
    public Task<Result> Handle(LeaveGroupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        User actor = userRepository.GetById(currentUser.GetRequiredUserId());
        
        IRoom room = roomRepository.GetById(new GroupId(request.GroupId));
        if (room is not Domain.Aggregates.Group.Group group)
            throw new EntityNotFoundException(typeof(Domain.Aggregates.Group.Group), new GroupId(request.GroupId));

        RoomDisconnectionContext? activeCallDisconnectionContext = null;

        Result<RoomDisconnectionContext> roomDisconnectionContextCreateResult =
            roomDisconnectionContextFactory.Create(group, actor);

        if (roomDisconnectionContextCreateResult.IsSuccess)
            activeCallDisconnectionContext = roomDisconnectionContextCreateResult.Value;

        Result<LeaveGroupResult> leaveResult = groupManagementService.Leave(
            new GroupLeaveContext(
                group,
                actor,
                activeCallDisconnectionContext
            ));
        if (leaveResult.IsFailure)
            return Task.FromResult(Result.Failure(leaveResult.Error));
        LeaveGroupResult result = leaveResult.Value;

        if (activeCallDisconnectionContext != null)
        {
            callRepository.Save(activeCallDisconnectionContext.ActiveCall);
            clientRepository.Save(activeCallDisconnectionContext.Client);
            if (activeCallDisconnectionContext.LastClient != null)
                clientRepository.Save(activeCallDisconnectionContext.LastClient);
        }

        if (result.ShouldDeleteGroup)
            roomRepository.Delete(group);
        else
            roomRepository.Save(group);
        userRepository.Save(actor);
        return Task.FromResult(Result.Success());
    }
}