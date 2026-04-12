using System.Collections.Concurrent;
using ApplicationLayer.Socket.Abstractions;
using Domain.Aggregates.Client;
using Domain.Aggregates.User;

namespace Infrastructure.Realtime;

public sealed class InMemorySocketSessionService : ISocketSessionService
{
    private readonly ConcurrentDictionary<string, (ClientId clientId, UserId userId)> _byConnection = new();
    private readonly ConcurrentDictionary<Guid, ConcurrentDictionary<string, byte>> _byUser = new();

    public void Bind(string connectionId, ClientId clientId, UserId userId)
    {
        _byConnection[connectionId] = (clientId, userId);
        _byUser.GetOrAdd(userId.Value, _ => new()).TryAdd(connectionId, 0);
    }

    public ClientId? Unbind(string connectionId)
    {
        if (!_byConnection.TryRemove(connectionId, out var tuple))
            return null;
        if (!_byUser.TryGetValue(tuple.userId.Value, out var set))
            return null;
        set.TryRemove(connectionId, out _);
        if (set.IsEmpty)
            _byUser.TryRemove(tuple.userId.Value, out _);
        return tuple.clientId;
    }

    public IReadOnlyCollection<string> GetUserConnections(UserId userId) =>
        _byUser.TryGetValue(userId.Value, out var set) ? set.Keys.ToArray() : [];
}