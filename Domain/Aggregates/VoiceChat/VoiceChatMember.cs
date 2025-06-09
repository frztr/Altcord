using Domain.Aggregates.ClientAggregate;
using Domain.Aggregates.UserAggregate;

namespace Domain.Aggregates.VoiceChatAggregate;

public class VoiceChatMember
{
    public UserId UserId { get; set; }

    public ClientId ClientId { get; set; }
}