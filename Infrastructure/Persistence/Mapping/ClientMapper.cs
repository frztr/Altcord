using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.VoiceChat;
using Infrastructure.Persistence.Entities;

namespace Infrastructure.Persistence.Mapping;

public sealed class ClientMapper : IEntityMapper<Client, ClientEntity>
{
    public ClientEntity ToEntity(Client domain) => new()
    {
        Id = domain.Id,
        UserId = domain.UserId,
        CurrentVoiceChatKind = ToVoiceChatKind(domain.VoiceChatId),
        CurrentVoiceChatId = domain.VoiceChatId?.Value
    };

    public Client ToDomain(ClientEntity entity)
    {
        IVoiceChatId? voiceChatId = entity.CurrentVoiceChatKind switch
        {
            VoiceChatKindEntity.VoiceChannel when entity.CurrentVoiceChatId.HasValue =>
                new VoiceChannelId(entity.CurrentVoiceChatId.Value),
            VoiceChatKindEntity.Call when entity.CurrentVoiceChatId.HasValue =>
                new CallId(entity.CurrentVoiceChatId.Value),
            _ => null
        };
        return Client.Create(entity.Id, entity.UserId, voiceChatId).UnwrapOrThrow("Client");
    }

    private VoiceChatKindEntity ToVoiceChatKind(IVoiceChatId? voiceChatId) =>
        voiceChatId switch
        {
            VoiceChannelId => VoiceChatKindEntity.VoiceChannel,
            CallId => VoiceChatKindEntity.Call,
            _ => VoiceChatKindEntity.None
        };

    public void ApplyToTracked(Client domain, ClientEntity tracked)
    {
        tracked.UserId = domain.UserId;
        tracked.CurrentVoiceChatKind = ToVoiceChatKind(domain.VoiceChatId);
        tracked.CurrentVoiceChatId = domain.VoiceChatId?.Value;
    }
}