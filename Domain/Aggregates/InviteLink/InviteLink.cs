using Domain.Aggregates.ServerAggregate;

namespace Domain.Aggregates.InviteLinkAggregate;

public class InviteLinkId : AbstractIdentity<Guid>
{
    public InviteLinkId(Guid id) : base(id)
    {
    }
}

public class InviteLink
{
    public InviteLink(
        InviteLinkId id,
        ServerId serverId,
        DateTime? expired
    )
    {
        this.Id = id;
        this.ServerId = serverId;
        this.Expired = expired;
    }
    public InviteLinkId Id { get; set; }

    public ServerId ServerId { get; set; }

    public DateTime? Expired { get; set; }
}