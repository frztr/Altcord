using Domain.Aggregates.InviteLink;

namespace Domain.Repositories;

/// <summary>
/// Репозиторий для управления <see cref="InviteLink"/>
/// </summary>
public interface IInviteLinkRepository : IRepository<InviteLinkId, InviteLink>
{
}
