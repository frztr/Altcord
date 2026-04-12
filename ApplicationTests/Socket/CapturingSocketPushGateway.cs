using ApplicationLayer.Socket.Abstractions;

namespace ApplicationTests.Socket;

public sealed class CapturingSocketPushGateway : ISocketPushGateway
{
    public List<(IReadOnlyCollection<string> ConnectionIds, string Method, object? Payload)> Calls { get; } = [];

    public Task PushToConnections(
        IReadOnlyCollection<string> connectionIds,
        string method,
        object payload,
        CancellationToken ct)
    {
        Calls.Add((connectionIds, method, payload));
        return Task.CompletedTask;
    }
}