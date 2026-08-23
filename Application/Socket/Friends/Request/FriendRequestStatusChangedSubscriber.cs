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
            FriendRequestStatus.Sent => PushFriendRequestReceivedAsync(@event),
            FriendRequestStatus.Accepted => PushFriendRequestChangedAsync(@event.From, @event.To, "accepted"),
            FriendRequestStatus.Declined => PushFriendRequestChangedAsync(@event.From, @event.To, "declined"),
            FriendRequestStatus.Cancelled => PushFriendRequestChangedAsync(@event.To, @event.From, "cancelled"),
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

    Task PushFriendRequestChangedAsync(UserId recipientId, UserId payloadUser, string eventStatus)
    {
        IReadOnlyCollection<string> connectionIds = socketSessionService.GetUserConnections(recipientId);
        if (connectionIds.Count == 0)
            return Task.CompletedTask;
        FriendRequestStatusChangedSocketDto payload = new FriendRequestStatusChangedSocketDto(@payloadUser.Value);
        return socketPushGateway.PushToConnections(
            connectionIds,
            $"friends.request.{eventStatus}",
            payload,
            CancellationToken.None);
    }
}