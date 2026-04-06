using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.VoiceChannel;

namespace Domain.Services.ServerManagement;

public record DeleteServerResult(
    Server DeletedServer,
    List<VoiceChannel> DeletedVoiceChannels,
    List<TextChannel> DeletedTextChannels,
    List<Client> DisconnectedClients
);
