using Domain.Aggregates.TextChannel;
using Domain.Errors;
using Domain.Repositories;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace Infrastructure.Persistence.Repositories;

public sealed class TextChannelRepository(AppDbContext db, ChannelMapper channelMapper) : ITextChannelRepository
{
    public TextChannelId GetNextId() => new(Guid.NewGuid());

    public TextChannel GetById(TextChannelId id) =>
        FindById(id) ?? throw new EntityNotFoundException(typeof(TextChannel), id);

    private IIncludableQueryable<TextChannelEntity, ICollection<TextChannelAllowedUserEntity>> GetBaseScope() =>
        db.TextChannels.Include(x => x.AllowedUsers);

    public TextChannel? FindById(TextChannelId id)
    {
        TextChannelEntity? entity = GetBaseScope()
            .FirstOrDefault(x => x.Id == id.Value);
        return entity is null ? null : channelMapper.ToDomain(entity);
    }

    public IEnumerable<TextChannel> GetAllById(IEnumerable<TextChannelId> ids)
    {
        HashSet<Guid> guidSet = ids.Select(x => x.Value).ToHashSet();
        return GetBaseScope()
            .Where(x => guidSet.Contains(x.Id)).AsEnumerable()
            .Select(channelMapper.ToDomain);
    }

    public void Add(TextChannel aggregate)
    {
        List<TextChannelAllowedUserEntity> allowed = aggregate.AllowedUsers
            .Select(u => new TextChannelAllowedUserEntity { TextChannelId = aggregate.Id.Value, UserId = u })
            .ToList();
        db.TextChannels.Add(channelMapper.ToEntity(aggregate, allowed));
        db.SaveChanges();
    }

    public void Delete(TextChannel aggregate)
    {
        TextChannelEntity? entity = GetBaseScope().FirstOrDefault(x => x.Id == aggregate.Id.Value);
        if (entity is null) return;
        channelMapper.ApplyToTracked(aggregate, entity);
        db.TextChannels.Remove(entity);
        db.SaveChanges();
    }

    public void Save(TextChannel aggregate)
    {
        var existing = GetBaseScope()
                           .FirstOrDefault(x => x.Id == aggregate.Id.Value)
                       ?? throw new EntityNotFoundException(typeof(TextChannel), aggregate.Id);
        channelMapper.ApplyToTracked(aggregate, existing);
        db.SaveChanges();
    }
}