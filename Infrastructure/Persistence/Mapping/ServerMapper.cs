using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.VoiceChannel;
using Infrastructure.Persistence.Entities;

namespace Infrastructure.Persistence.Mapping;

public sealed class ServerMapper
{
    public ServerEntity ToEntity(Server domain) => new()
    {
        Id = domain.Id,
        OwnerUserId = domain.Owner,
        Name = domain.Name
    };
    public Server ToDomain(ServerEntity entity)
    {
        var textIds = entity.TextChannels.Select(x => new TextChannelId(x.Id)).ToList();
        var voiceIds = entity.VoiceChannels.Select(x => new VoiceChannelId(x.Id)).ToList();
        return Server.Create(entity.Id, entity.OwnerUserId, entity.Name, textIds, voiceIds)
            .UnwrapOrThrow("Server");
    }
    
    public void ApplyToTracked(Server domain, ServerEntity tracked)
    {
        tracked.OwnerUserId = domain.Owner;
        tracked.Name = domain.Name;
    }
}