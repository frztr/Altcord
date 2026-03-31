namespace Infrastructure.Persistence.Mapping;

public interface IEntityMapper<TDomain, TEntity>
{
    TEntity ToEntity(TDomain domain);
    TDomain ToDomain(TEntity entity);
}