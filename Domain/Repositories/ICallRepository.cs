using Domain.Aggregates.CallAggregate;

namespace Domain.Repositories;

/// <summary>
/// Репозиторий для управления <see cref="Call"/>
/// </summary>
public interface ICallRepository : IRepository<CallId, Call>
{

}
