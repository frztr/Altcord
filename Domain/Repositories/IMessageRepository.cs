using Domain.Aggregates.MessageAggregate;

namespace Domain.Repositories;

public interface IMessageRepository
{
    public Message GetById(MessageId messageId);

    public void Save(Message message);

    public void Add(Message message);
}