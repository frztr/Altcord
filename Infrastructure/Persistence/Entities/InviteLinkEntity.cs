using Domain.Aggregates.InviteLink;
using Domain.Aggregates.Server;

namespace Infrastructure.Persistence.Entities;

public class InviteLinkEntity
{
    public InviteLinkId Id { get; set; } = null!;
    public ServerId ServerId { get; set; } = null!;
    public DateTime? Expired { get; set; }
}