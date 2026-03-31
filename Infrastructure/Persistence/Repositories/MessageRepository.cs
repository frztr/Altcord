using Domain.Aggregates.Message;
using Domain.Errors;
using Domain.Repositories;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace Infrastructure.Persistence.Repositories;

public sealed class MessageRepository(AppDbContext db, MessageMapper mapper) : IMessageRepository
{
    public MessageId GetNextId() => new(Guid.NewGuid());

    public Message GetById(MessageId id) =>
        FindById(id) ?? throw new EntityNotFoundException(typeof(Message), id);

    private IIncludableQueryable<MessageEntity, ICollection<MessageAttachmentEntity>> GetBaseScope() => db.Messages
        .Include(x => x.Attachments);

    public Message? FindById(MessageId id)
    {
        MessageEntity? entity = GetBaseScope()
            .FirstOrDefault(x => x.Id.Equals(id));
        return entity is null ? null : mapper.ToDomain(entity);
    }

    public IEnumerable<Message> GetAllById(IEnumerable<MessageId> ids) => GetBaseScope()
        .Where(x => ids.ToHashSet().Contains(x.Id))
        .ToList()
        .Select(mapper.ToDomain);

    public void Add(Message aggregate)
    {
        db.Messages.Add(mapper.ToEntity(aggregate));
        db.SaveChanges();
    }

    public void Delete(Message aggregate)
    {
        MessageEntity? entity = db.Messages.FirstOrDefault(x => x.Id.Equals(aggregate.Id));
        if (entity is null) return;
        db.Messages.Remove(entity);
        db.SaveChanges();
    }

    public void Save(Message aggregate)
    {
        MessageEntity existing = GetBaseScope().FirstOrDefault(x => x.Id.Equals(aggregate.Id))
                                 ?? throw new EntityNotFoundException(typeof(Message), aggregate.Id);
        mapper.ApplyToTracked(aggregate, existing);
        db.SaveChanges();
    }
}