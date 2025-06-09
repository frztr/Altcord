using Domain.Aggregates.UserAggregate;

namespace Domain.Repositories;

public interface IUserRepository
{
    public User getById(UserId userId);
}