using Domain.Aggregates.Client;
using Domain.Aggregates.User;

namespace ApplicationLayer.Socket.Abstractions;

public interface ISocketSessionService
{
    void Bind(string connectionId, ClientId clientId, UserId userId);
    ClientId? Unbind(string connectionId);
    IReadOnlyCollection<string> GetUserConnections(UserId userId);
}