using ApplicationLayer.Socket.Abstractions;
using Microsoft.AspNetCore.SignalR;

namespace WebApp.Socket;

public sealed class SignalRSocketPushGateway(IHubContext<SocketConnectHub> hubContext) : ISocketPushGateway
{
    public Task PushToConnections(
        IReadOnlyCollection<string> connectionIds,
        string method,
        object payload,
        CancellationToken ct)
    {
        if (connectionIds.Count == 0) return Task.CompletedTask;
        return hubContext.Clients.Clients(connectionIds).SendAsync(method, payload, ct);
    }
}