using ApplicationLayer.Socket.Abstractions;
using Domain;
using Domain.Aggregates.Room;
using Domain.Aggregates.User;
using Domain.Events.Group;
using Domain.Repositories;

namespace ApplicationLayer.Socket.Group;

public sealed class GroupMemberAddedEventSubscriber(
    IRoomRepository roomRepository,
    ISocketSessionService socketSessionService,
    ISocketPushGateway socketPushGateway
) : ISubscriber<GroupMemberAddedEvent>
{
    public async Task Handle(GroupMemberAddedEvent @event)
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
        GroupMemberAddedSocketDto payload = new(
            @event.GroupId.Value,
            @event.AddedByUserId.Value,
            @event.AddedUserId.Value);
        await socketPushGateway.PushToConnections(
            connectionIds.ToList(),
            "group.member.added",
            payload,
            CancellationToken.None);
    }
}
