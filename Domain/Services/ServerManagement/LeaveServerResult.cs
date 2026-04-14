using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;

namespace Domain.Services.ServerManagement;

public sealed record LeaveServerResult(
    User LeftUser,
    Server Server,
    List<Client> DisconnectedClients);
