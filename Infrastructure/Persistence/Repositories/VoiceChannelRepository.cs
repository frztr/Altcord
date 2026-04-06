using Domain.Aggregates.VoiceChannel;
using Domain.Errors;
using Domain.Repositories;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace Infrastructure.Persistence.Repositories;

public sealed class VoiceChannelRepository(AppDbContext db, ChannelMapper channelMapper) : IVoiceChannelRepository
{
    public VoiceChannelId GetNextId() => new(Guid.NewGuid());

    public VoiceChannel GetById(VoiceChannelId id) =>
        FindById(id) ?? throw new EntityNotFoundException(typeof(VoiceChannel), id);

    private IIncludableQueryable<VoiceChannelEntity, ICollection<VoiceChannelClientEntity>> GetBaseScope() =>
        db.VoiceChannels
            .Include(x => x.AllowedUsers)
            .Include(x => x.ActiveClients);

    public VoiceChannel? FindById(VoiceChannelId id)
    {
        var entity = GetBaseScope()
            .FirstOrDefault(x => x.Id == id.Value);
        return entity is null ? null : channelMapper.ToDomain(entity);
    }

    public IEnumerable<VoiceChannel> GetAllById(IEnumerable<VoiceChannelId> ids)
    {
        var guidSet = ids.Select(x => x.Value).ToHashSet();
        return GetBaseScope()
            .Where(x => guidSet.Contains(x.Id))
            .AsEnumerable()
            .Select(channelMapper.ToDomain);
    }

    public void Add(VoiceChannel aggregate)
    {
        var allowed = aggregate.AllowedUsers
            .Select(u => new VoiceChannelAllowedUserEntity { VoiceChannelId = aggregate.Id.Value, UserId = u });
        var clients = aggregate.Clients
            .Select(c => new VoiceChannelClientEntity
            {
                VoiceChannelId = aggregate.Id.Value,
                ClientId = c.ClientId,
                UserId = c.UserId
            });
        db.VoiceChannels.Add(channelMapper.ToEntity(aggregate, allowed, clients));
        db.SaveChanges();
    }

    public void Delete(VoiceChannel aggregate)
    {
        var entity = GetBaseScope().FirstOrDefault(x => x.Id == aggregate.Id.Value);
        if (entity is null) return;
        channelMapper.ApplyToTracked(aggregate, entity);
        db.VoiceChannels.Remove(entity);
        db.SaveChanges();
    }

    public void Save(VoiceChannel aggregate)
    {
        var existing = GetBaseScope().FirstOrDefault(x => x.Id == aggregate.Id.Value)
                       ?? throw new EntityNotFoundException(typeof(VoiceChannel), aggregate.Id);
        channelMapper.ApplyToTracked(aggregate, existing);
        db.SaveChanges();
    }
}