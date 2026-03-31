using Domain.Aggregates.Server;
using Domain.Errors;
using Domain.Repositories;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace Infrastructure.Persistence.Repositories;

public sealed class ServerRepository(AppDbContext db, ServerMapper serverMapper) : IServerRepository
{
    public ServerId GetNextId() => new(Guid.NewGuid());

    public Server GetById(ServerId id) =>
        FindById(id) ?? throw new EntityNotFoundException(typeof(Server), id);

    private IIncludableQueryable<ServerEntity, ICollection<VoiceChannelEntity>> GetBaseScope() => db.Servers
        .Include(x => x.TextChannels)
        .Include(x => x.VoiceChannels);

    public Server? FindById(ServerId id)
    {
        ServerEntity? entity = GetBaseScope()
            .FirstOrDefault(x => x.Id.Equals(id));
        if (entity is null) return null;
        return serverMapper.ToDomain(entity);
    }

    public IEnumerable<Server> GetAllById(IEnumerable<ServerId> ids) => GetBaseScope()
        .Where(x => ids.ToHashSet().Contains(x.Id)).AsEnumerable()
        .Select(serverMapper.ToDomain).ToList();

    public void Add(Server aggregate)
    {
        db.Servers.Add(serverMapper.ToEntity(aggregate));
        db.SaveChanges();
    }

    public void Delete(Server aggregate)
    {
        ServerEntity? entity = db.Servers.FirstOrDefault(x => x.Id.Equals(aggregate.Id));
        if (entity is null) return;
        db.Servers.Remove(entity);
        db.SaveChanges();
    }

    public void Save(Server aggregate)
    {
        ServerEntity existing = db.Servers.FirstOrDefault(x => x.Id.Equals(aggregate.Id))
                                ?? throw new EntityNotFoundException(typeof(Server), aggregate.Id);
        serverMapper.ApplyToTracked(aggregate, existing);
        db.SaveChanges();
    }
}