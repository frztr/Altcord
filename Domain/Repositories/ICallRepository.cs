using Domain.Aggregates.CallAggregate;

namespace Domain.Repositories;

public interface ICallRepository : IRepository<CallId, Call>
{

}
