using Domain.Events.Chat;
using Domain.Events.Group;
using Domain.Services.RoomCalling;
using Domain.Utils;

namespace Domain.Services.GroupManagement;

public sealed class GroupManagementService(
    RoomCallingService roomCallingService,
    IDomainEventSink domainEventSink)
{
    public Result<LeaveGroupResult> Leave(GroupLeaveContext groupLeaveContext)
    {
        ArgumentNullException.ThrowIfNull(groupLeaveContext);
        Result removeResult = groupLeaveContext.Group.RemoveUser(groupLeaveContext.Actor);
        if (removeResult.IsFailure)
            return Result<LeaveGroupResult>.Failure(removeResult.Error);

        RoomDisconnectionContext? callDisconnectionContext = groupLeaveContext.ActiveCallDisconnectionContext;

        if (callDisconnectionContext is not null)
        {
            Result leaveCallResult = roomCallingService.LeaveCall(callDisconnectionContext);
            if (leaveCallResult.IsFailure)
                return Result<LeaveGroupResult>.Failure(leaveCallResult.Error);
        }

        bool shouldDeleteGroup = groupLeaveContext.Group.Users.Count == 0;
        if (shouldDeleteGroup)
        {
            domainEventSink.Enqueue(new ChatDestroyEvent(groupLeaveContext.Group.Id));
        }
        else
        {
            domainEventSink.Enqueue(new GroupMemberLeftEvent(
                groupLeaveContext.Group.Id,
                groupLeaveContext.Actor.Id));
        }

        return Result<LeaveGroupResult>.Success(new LeaveGroupResult(shouldDeleteGroup));
    }
}
