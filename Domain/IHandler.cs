using Domain.Events;

namespace Domain;

public interface IHandler<T> where T : IDomainEvent
{
    public void Handle(T _event);
}