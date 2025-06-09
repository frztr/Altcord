using Domain.Aggregates.ClientAggregate;
using Domain.Events;

namespace Domain.Aggregates.VoiceChatAggregate;

public class VoiceChatId : AbstractIdentity<Guid>
{
    public VoiceChatId(Guid id) : base(id)
    {
    }

    public override bool Equals(object obj)
    {

        if (obj == null || GetType() != obj.GetType())
        {
            return false;
        }

        return this.Value.Equals(((VoiceChatId)obj).Value);
    }
}

public class VoiceChat
{
    public VoiceChatId Id { get; set; }

    public List<VoiceChatMember> Members { get; set; } = new List<VoiceChatMember>();
    public VoiceChat(VoiceChatId id)
    {
        this.Id = id;
    }

    public void Connect(Client client)
    {
        if (this.Members.Count + 1 > 100)
            throw new Exception("Клиентов голосового чата не может быть более 100.");
        if (this.Members.Select(x=>x.ClientId).Contains(client.Id))
            throw new Exception("Клиент уже подключен к этому каналу");
        var member = new VoiceChatMember()
        {
            ClientId = client.Id,
            UserId = client.UserId
        };

        Members.Add(member);
    }

    public void Disconnect(Client client)
    {
        var member = Members.FirstOrDefault(x => x.ClientId.Equals(client.Id));
        Members.Remove(member);
    }
}