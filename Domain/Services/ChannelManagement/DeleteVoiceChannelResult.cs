using Domain.Aggregates.Client;

namespace Domain.Services.ChannelManagement;

/// <summary>
/// Результат удаления голосового канала
/// </summary>
/// <param name="DisconnectedClients">Список отключенных клиентов</param>
public record DeleteVoiceChannelResult(List<Client> DisconnectedClients);
