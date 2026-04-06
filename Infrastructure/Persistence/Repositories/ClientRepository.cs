using Domain.Aggregates.Client;
using Domain.Entities.VoiceChat;
using Domain.Errors;
using Domain.Repositories;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;

namespace Infrastructure.Persistence.Repositories;

public sealed class ClientRepository(AppDbContext db, ClientMapper clientMapper) : IClientRepository
{
    public ClientId GetNextId() => new(Guid.NewGuid());

    public Client GetById(ClientId id) =>
        FindById(id) ?? throw new EntityNotFoundException(typeof(Client), id);

    public Client? FindById(ClientId id)
    {
        ClientEntity? entity = db.Clients.FirstOrDefault(x => x.Id.Equals(id));
        return entity == null ? null : clientMapper.ToDomain(entity);
    }

    public IEnumerable<Client> GetAllById(IEnumerable<ClientId> ids) => db.Clients
        .Where(x => ids.ToHashSet().Contains(x.Id)).AsEnumerable()
        .Select(clientMapper.ToDomain);

    public void Add(Client aggregate)
    {
        db.Clients.Add(clientMapper.ToEntity(aggregate));
        db.SaveChanges();
    }

    public void Delete(Client aggregate)
    {
        ClientEntity? entity = db.Clients.FirstOrDefault(x => x.Id.Equals(aggregate.Id));
        if (entity is null) return;
        db.Clients.Remove(entity);
        db.SaveChanges();
    }

    public void Save(Client aggregate)
    {
        ClientEntity entity = db.Clients.FirstOrDefault(x => x.Id.Equals(aggregate.Id))
                              ?? throw new EntityNotFoundException(typeof(Client), aggregate.Id);
        clientMapper.ApplyToTracked(aggregate, entity);
        db.SaveChanges();
    }

    public IReadOnlyList<Client> FindConnectedToVoiceChats(IReadOnlyCollection<IVoiceChatId> voiceChatIds)
    {
        if (voiceChatIds.Count == 0)
            return [];
        HashSet<Guid> chatGuids = voiceChatIds.Select(v => v.Value).ToHashSet();
        return db.Clients
            .Where(c => c.CurrentVoiceChatId.HasValue
                        && chatGuids.Contains(c.CurrentVoiceChatId.Value))
            .AsEnumerable()
            .Select(clientMapper.ToDomain)
            .ToList();
    }
}