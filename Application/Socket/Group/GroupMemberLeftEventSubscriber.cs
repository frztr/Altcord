using ApplicationLayer.Socket.Abstractions;
using Domain;
using Domain.Aggregates.Room;
using Domain.Aggregates.User;
using Domain.Events.Group;
using Domain.Repositories;

namespace ApplicationLayer.Socket.Group;

public sealed class GroupMemberLeftEventSubscriber(
    IRoomRepository roomRepository,
    ISocketSessionService socketSessionService,
    ISocketPushGateway socketPushGateway
) : ISubscriber<GroupMemberLeftEvent>
{
    public async Task Handle(GroupMemberLeftEvent @event)
    {
        IRoom? room = roomRepository.FindById(@event.GroupId);
        if (room == null || room is not Domain.Aggregates.Group.Group group)
            return;
        HashSet<string> connectionIds = [];
        foreach (UserId memberId in group.Users)
        {
            foreach (string connectionId in socketSessionService.GetUserConnections(memberId))
                connectionIds.Add(connectionId);
        }

        if (connectionIds.Count == 0)
            return;
        GroupMemberLeaveSocketDto payload = new(
            @event.GroupId.Value,
            @event.LeftUserId.Value);
        await socketPushGateway.PushToConnections(
            connectionIds.ToList(),
            "group.member.leave",
            payload,
            CancellationToken.None);
    }
}