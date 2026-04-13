using Domain.Aggregates.TextChannel;

namespace Domain.Repositories;

/// <summary>
/// Репозиторий для <see cref="TextChannel"/>
/// </summary>
public interface ITextChannelRepository : IRepository<TextChannelId, TextChannel>
{
}
