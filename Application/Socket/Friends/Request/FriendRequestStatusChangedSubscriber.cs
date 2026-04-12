using ApplicationLayer.DTO;
using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Socket.Friends.Request.Accepted;
using Domain;
using Domain.Aggregates.User;
using Domain.Events.User;
using Domain.Repositories;

namespace ApplicationLayer.Socket.Friends.Request;

public sealed class FriendRequestStatusChangedSubscriber(
    ISocketSessionService socketSessionService,
    ISocketPushGateway socketPushGateway,
    IUserRepository userRepository
) : ISubscriber<FriendRequestStatusChanged>
{
    public Task Handle(FriendRequestStatusChanged @event)
    {
        return @event.Status switch
        {
            FriendRequestStatus.SENT => PushFriendRequestReceivedAsync(@event),
            FriendRequestStatus.ACCEPTED => PushFriendRequestAcceptedAsync(@event),
            _ => Task.CompletedTask
        };
    }
    
    Task PushFriendRequestReceivedAsync(FriendRequestStatusChanged @event)
    {
        User? fromUser = userRepository.FindById(@event.From);
        IReadOnlyCollection<string> connectionIds = socketSessionService.GetUserConnections(@event.To);
        if (connectionIds.Count == 0 || fromUser == null)
            return Task.CompletedTask;
        SimpleUserDto payload = new SimpleUserDto(fromUser.Id.Value, fromUser.Name);
        return socketPushGateway.PushToConnections(
            connectionIds,
            "friends.request.received",
            payload,
            CancellationToken.None);
    }
    
    Task PushFriendRequestAcceptedAsync(FriendRequestStatusChanged @event)
    {
        IReadOnlyCollection<string> connectionIds = socketSessionService.GetUserConnections(@event.From);
        if (connectionIds.Count == 0)
            return Task.CompletedTask;
        FriendRequestAcceptedSocketDto payload = new FriendRequestAcceptedSocketDto(@event.To.Value);
        return socketPushGateway.PushToConnections(
            connectionIds,
            "friends.request.accepted",
            payload,
            CancellationToken.None);
    }
}