using Domain.Aggregates.InviteLink;
using Domain.Errors;
using Domain.Repositories;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;

namespace Infrastructure.Persistence.Repositories;

public sealed class InviteLinkRepository(AppDbContext db, InviteLinkMapper mapper) : IInviteLinkRepository
{
    public InviteLinkId GetNextId() => new(Guid.NewGuid());

    public InviteLink GetById(InviteLinkId id) =>
        FindById(id) ?? throw new EntityNotFoundException(typeof(InviteLink), id);

    public InviteLink? FindById(InviteLinkId id)
    {
        InviteLinkEntity? entity = db.InviteLinks.FirstOrDefault(x => x.Id.Equals(id));
        return entity is null ? null : mapper.ToDomain(entity);
    }

    public IEnumerable<InviteLink> GetAllById(IEnumerable<InviteLinkId> ids)
    {
        HashSet<InviteLinkId> set = ids.ToHashSet();
        return db.InviteLinks
            .Where(x => set.Contains(x.Id))
            .AsEnumerable()
            .Select(mapper.ToDomain)
            .ToList();
    }

    public void Add(InviteLink aggregate)
    {
        db.InviteLinks.Add(mapper.ToEntity(aggregate));
        db.SaveChanges();
    }

    public void Delete(InviteLink aggregate)
    {
        InviteLinkEntity? entity = db.InviteLinks.FirstOrDefault(x => x.Id.Equals(aggregate.Id));
        if (entity is null) return;
        db.InviteLinks.Remove(entity);
        db.SaveChanges();
    }

    public void Save(InviteLink aggregate)
    {
        InviteLinkEntity existing = db.InviteLinks.FirstOrDefault(x => x.Id.Equals(aggregate.Id))
                                    ?? throw new EntityNotFoundException(typeof(InviteLink), aggregate.Id);
        existing.ServerId = aggregate.ServerId;
        existing.Expired = aggregate.Expired;
        db.SaveChanges();
    }
}