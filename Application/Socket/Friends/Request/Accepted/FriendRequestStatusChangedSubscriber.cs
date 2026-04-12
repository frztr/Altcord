using ApplicationLayer.Socket.Abstractions;
using Domain;
using Domain.Events.User;

namespace ApplicationLayer.Socket.Friends.Request.Accepted;

public sealed class FriendRequestStatusChangedSubscriber(
    ISocketSessionService socketSessionService,
    ISocketPushGateway socketPushGateway
) : ISubscriber<FriendRequestStatusChanged>
{
    public Task Handle(FriendRequestStatusChanged @event)
    {
        if (@event.Status != FriendRequestStatus.ACCEPTED)
            return Task.CompletedTask;
        IReadOnlyCollection<string> connectionIds = socketSessionService.GetUserConnections(@event.From);
        if (connectionIds.Count == 0)
            return Task.CompletedTask;
        var payload = new FriendRequestAcceptedSocketDto(@event.To.Value);
        return socketPushGateway.PushToConnections(
            connectionIds,
            "friends.request.accepted",
            payload,
            CancellationToken.None);
    }
}