using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.VoiceChannel;

namespace Domain.Services.ServerManagement;

/// <summary>
/// Результат удаления сервера
/// </summary>
/// <param name="DeletedServer">удаленный сервер</param>
/// <param name="DeletedVoiceChannels">список удаленных голосовых каналов</param>
/// <param name="DeletedTextChannels">список удаленных текстовых каналов</param>
/// <param name="DisconnectedClients">список отключенных клиентов голосовых каналов сервера</param>
public record DeleteServerResult(
    Server DeletedServer,
    List<VoiceChannel> DeletedVoiceChannels,
    List<TextChannel> DeletedTextChannels,
    List<Client> DisconnectedClients
);
