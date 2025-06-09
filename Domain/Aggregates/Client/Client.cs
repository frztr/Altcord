using Domain.Aggregates.UserAggregate;
using Domain.Aggregates.VoiceChatAggregate;

namespace Domain.Aggregates.ClientAggregate;

public class ClientId : AbstractIdentity<Guid>
{
    public ClientId(Guid id) : base(id)
    {
    }
    
    public override bool Equals(object obj)
    {

        if (obj == null || GetType() != obj.GetType())
        {
            return false;
        }

        return this.Value.Equals(((ClientId)obj).Value);
    }
    
}

public class Client
{
    public ClientId Id { get; set; }
    public UserId UserId { get; set; }
    public VoiceChatId VoiceChatId { get; set; }

    public Client(ClientId id, UserId userId, VoiceChatId voiceChatId)
    {
        this.Id = id;
        this.UserId = userId;
        this.VoiceChatId = voiceChatId;
    }
}