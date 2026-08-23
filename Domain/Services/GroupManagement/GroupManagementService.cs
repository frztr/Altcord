using Domain.Events.Chat;
using Domain.Events.Group;
using Domain.Services.VoiceConnection;
using Domain.Utils;

namespace Domain.Services.GroupManagement;

/// <summary>
/// Сервис управления группами
/// </summary>
/// <param name="voiceConnectionService"><see cref="VoiceConnectionService"/></param>
/// <param name="domainEventSink"><see cref="IDomainEventSink"/></param>
public sealed class GroupManagementService(
    VoiceConnectionService voiceConnectionService,
    IDomainEventSink domainEventSink)
{
    /// <summary>
    /// Выполнить выход пользователя из группы
    /// </summary>
    /// <param name="groupLeaveContext"><see cref="GroupLeaveContext"/></param>
    /// <returns><see cref="LeaveGroupResult"/></returns>
    public Result<LeaveGroupResult> Leave(GroupLeaveContext groupLeaveContext)
    {
        ArgumentNullException.ThrowIfNull(groupLeaveContext);

        VoiceDisconnectionContext? callDisconnectionContext = null;
        if (groupLeaveContext.ActiveCallDisconnectionContext != null)
        {
            callDisconnectionContext = new VoiceDisconnectionContext(
                new RoomVoiceConnection(
                    groupLeaveContext.ActiveCallDisconnectionContext.Room,
                    groupLeaveContext.ActiveCallDisconnectionContext.ActiveCall,
                    groupLeaveContext.ActiveCallDisconnectionContext.LastClient),
                groupLeaveContext.ActiveCallDisconnectionContext.Client
            );
        }

        if (callDisconnectionContext is not null)
        {
            Result leaveCallResult = voiceConnectionService.Disconnect(callDisconnectionContext);
            if (leaveCallResult.IsFailure)
                return Result<LeaveGroupResult>.Failure(leaveCallResult.Error);
        }

        Result removeResult = groupLeaveContext.Group.RemoveUser(groupLeaveContext.Actor);
        if (removeResult.IsFailure)
            return Result<LeaveGroupResult>.Failure(removeResult.Error);

        domainEventSink.Enqueue(new GroupMemberLeftEvent(
            groupLeaveContext.Group.Id,
            groupLeaveContext.Actor.Id));

        bool shouldDeleteGroup = groupLeaveContext.Group.Users.Count == 0;
        if (shouldDeleteGroup)
        {
            domainEventSink.Enqueue(new ChatDestroyEvent(groupLeaveContext.Group.Id));
        }

        return Result<LeaveGroupResult>.Success(new LeaveGroupResult(shouldDeleteGroup));
    }

    /// <summary>
    /// Добавление пользователя в группу
    /// </summary>
    /// <param name="groupAddUserContext"><see cref="GroupLeaveContext"/></param>
    /// <returns>результат добавления пользователя в группу</returns>
    public Result AddUser(GroupAddUserContext groupAddUserContext)
    {
        ArgumentNullException.ThrowIfNull(groupAddUserContext);
        if (!groupAddUserContext.Group.Users.Contains(groupAddUserContext.Actor.Id))
            return Result.Failure("Только участник группы может добавлять пользователей.");
        Result addUserResult = groupAddUserContext.Group.AddUser(groupAddUserContext.AddedUser);
        if (addUserResult.IsFailure)
            return addUserResult;
        domainEventSink.Enqueue(new GroupMemberAddedEvent(
            groupAddUserContext.Group.Id,
            groupAddUserContext.Actor.Id,
            groupAddUserContext.AddedUser.Id));
        return Result.Success();
    }
}
