using Domain.Aggregates.InviteLink;
using Infrastructure.Persistence.Entities;

namespace Infrastructure.Persistence.Mapping;

public class InviteLinkMapper : IEntityMapper<InviteLink, InviteLinkEntity>
{
    public InviteLinkEntity ToEntity(InviteLink domain) =>
        new()
        {
            Id = domain.Id,
            ServerId = domain.ServerId,
            Expired = domain.Expired
        };

    public InviteLink ToDomain(InviteLinkEntity entity) =>
        InviteLink.Create(entity.Id, entity.ServerId, entity.Expired).Value;
}