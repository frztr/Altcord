using ApplicationLayer.DTO;
using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Socket.Group;
using Domain;
using Domain.Aggregates.User;
using Domain.Events.Group;
using Domain.Repositories;

namespace Infrastructure.Socket.Group;

public sealed class GroupCreatedEventSubscriber(
    ISocketSessionService socketSessionService,
    ISocketPushGateway socketPushGateway,
    IUserRepository userRepository
) : ISubscriber<GroupCreatedEvent>
{
    public async Task Handle(GroupCreatedEvent @event)
    {
        HashSet<string> connectionIds = [];
        foreach (UserId memberId in @event.MemberIds)
        {
            if (memberId.Equals(@event.CreatedBy))
                continue;
            foreach (string connectionId in socketSessionService.GetUserConnections(memberId))
                connectionIds.Add(connectionId);
        }

        if (connectionIds.Count == 0)
            return;

        List<SimpleUserDto> membersDto = userRepository.GetAllById(@event.MemberIds)
            .Select(member => new SimpleUserDto(member.Id.Value, member.Name)).ToList();

        GroupCreatedSocketDto payload = new(
            @event.GroupId.Value,
            membersDto);
        
        await socketPushGateway.PushToConnections(
            connectionIds.ToList(),
            "group.created",
            payload,
            CancellationToken.None);
    }
}