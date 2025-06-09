using Domain.Aggregates.ChatAggregate;

namespace Domain.Repositories;

public interface IChatRepository
{
    public Chat GetById(ChatId id);
    public ChatId getNextId();

    public void Add(Chat chat);

    public void Delete(Chat chat);
    
}