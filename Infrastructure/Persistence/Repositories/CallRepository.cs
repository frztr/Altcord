using Domain.Aggregates.CallAggregate;
using Domain.Errors;
using Domain.Repositories;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class CallRepository(AppDbContext db, CallMapper mapper) : ICallRepository
{
    public CallId GetNextId() => new(Guid.NewGuid());

    public Call GetById(CallId id) =>
        FindById(id) ?? throw new EntityNotFoundException(typeof(Call), id);

    public Call? FindById(CallId id)
    {
        CallEntity? entity = db.Calls
            .Include(x => x.Clients)
            .FirstOrDefault(x => x.Id.Equals(id));
        return entity is null ? null : mapper.ToDomain(entity);
    }

    public IEnumerable<Call> GetAllById(IEnumerable<CallId> ids) => db.Calls
        .Include(x => x.Clients)
        .Where(x => ids.ToHashSet().Contains(x.Id)).AsEnumerable()
        .Select(mapper.ToDomain)
        .ToList();

    public void Add(Call aggregate)
    {
        db.Calls.Add(mapper.ToEntity(aggregate));
        db.SaveChanges();
    }

    public void Delete(Call aggregate)
    {
        CallEntity? entity = db.Calls.FirstOrDefault(x => x.Id.Equals(aggregate.Id));
        if (entity is null) return;
        db.Calls.Remove(entity);
        db.SaveChanges();
    }

    public void Save(Call aggregate)
    {
        CallEntity existing = db.Calls
                                  .Include(x => x.Clients)
                                  .FirstOrDefault(x => x.Id.Equals(aggregate.Id))
                              ?? throw new EntityNotFoundException(typeof(Call), aggregate.Id);
        mapper.ApplyToTracked(aggregate, existing);
        db.SaveChanges();
    }
}