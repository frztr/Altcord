using Domain.Aggregates.Client;

namespace Domain.Services.ChannelManagement;

public record DeleteVoiceChannelResult(List<Client> DisconnectedClients);
