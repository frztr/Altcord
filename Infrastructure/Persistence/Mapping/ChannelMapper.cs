using Domain.Aggregates.Client;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.VoiceChannel;
using Domain.Entities.Channel;
using Infrastructure.Persistence.Entities;

namespace Infrastructure.Persistence.Mapping;

public class ChannelMapper
{
    public TextChannelEntity ToEntity(TextChannel domain, IEnumerable<TextChannelAllowedUserEntity> allowed) => new()
    {
        Id = domain.Id.Value,
        ServerId = domain.ServerId,
        Name = domain.Name,
        IsPrivate = domain.IsPrivate,
        AllowedUsers = allowed.ToList()
    };

    public TextChannel ToDomain(TextChannelEntity entity)
    {
        var allowed = entity.AllowedUsers.Select(x => x.UserId).ToList();
        return TextChannel.Create(
            new TextChannelId(entity.Id),
            entity.Name,
            entity.ServerId,
            entity.IsPrivate,
            allowed
        ).UnwrapOrThrow("TextChannel");
    }

    public VoiceChannelEntity ToEntity(VoiceChannel domain,
        IEnumerable<VoiceChannelAllowedUserEntity> allowed,
        IEnumerable<VoiceChannelClientEntity> clients) => new()
    {
        Id = domain.Id.Value,
        ServerId = domain.ServerId,
        Name = domain.Name,
        IsPrivate = domain.IsPrivate,
        AllowedUsers = allowed.ToList(),
        ActiveClients = clients.ToList()
    };

    public VoiceChannel ToDomain(VoiceChannelEntity entity)
    {
        var allowed = entity.AllowedUsers.Select(x => x.UserId).ToList();
        var activeClients = entity.ActiveClients
            .Select(x => Client.Create(x.ClientId, x.UserId).UnwrapOrThrow("VoiceChannelClient->Client"))
            .ToList();
        return VoiceChannel.Create(
            new VoiceChannelId(entity.Id),
            entity.Name,
            entity.ServerId,
            entity.IsPrivate,
            allowed,
            activeClients
        ).UnwrapOrThrow("VoiceChannel");
    }

    private void ApplyChannelToTracked(Channel domain, ChannelEntity entity)
    {
        entity.Name = domain.Name;
        entity.IsPrivate = domain.IsPrivate;
        entity.ServerId = domain.ServerId;
    }

    public void ApplyToTracked(TextChannel domain, TextChannelEntity entity)
    {
        ApplyChannelToTracked(domain, entity);
        entity.AllowedUsers = domain.AllowedUsers
            .Select(u => new TextChannelAllowedUserEntity { TextChannelId = domain.Id.Value, UserId = u })
            .ToList();
    }

    public void ApplyToTracked(VoiceChannel domain, VoiceChannelEntity entity)
    {
        ApplyChannelToTracked(domain, entity);
        entity.AllowedUsers = domain.AllowedUsers
            .Select(u => new VoiceChannelAllowedUserEntity { VoiceChannelId = domain.Id.Value, UserId = u })
            .ToList();
        entity.ActiveClients = domain.Clients
            .Select(c => new VoiceChannelClientEntity
            {
                VoiceChannelId = domain.Id.Value,
                ClientId = c.ClientId,
                UserId = c.UserId
            }).ToList();
    }
}