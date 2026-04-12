namespace ApplicationLayer.Socket.Abstractions;

public interface ISocketPushGateway
{
    Task PushToConnections(
        IReadOnlyCollection<string> connectionIds,
        string method,
        object payload,
        CancellationToken ct);
}