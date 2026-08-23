using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;

namespace Domain.Services.ServerManagement;

/// <summary>
/// Результат выхода пользователя с сервера
/// </summary>
/// <param name="LeftUser">пользователь, покинувший сервер</param>
/// <param name="Server">сервер, с которого выполнен выход</param>
/// <param name="DisconnectedClients">список, отключаемых активных клиентов голосового канала</param>
public sealed record LeaveServerResult(
    User LeftUser,
    Server Server,
    List<Client> DisconnectedClients);
