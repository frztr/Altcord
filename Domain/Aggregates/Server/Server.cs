using Domain.Aggregates.ChatAggregate;
using Domain.Aggregates.TextChannelAggregate;
using Domain.Aggregates.UserAggregate;
using Domain.Aggregates.VoiceChannelAggregate;
using Domain.Aggregates.VoiceChatAggregate;

namespace Domain.Aggregates.ServerAggregate;

public class ServerId : AbstractIdentity<Guid>
{
    public ServerId(Guid id) : base(id)
    {
    }
}

public class Server
{
    public ServerId Id { get; }

    public UserId Host { get; }

    public string Name { get; }

    public List<TextChannelId> TextChannels { get; set; }

    public List<VoiceChannelId> VoiceChannels { get; set; }

    public Server(
        ServerId id,
        UserId host,
        string name
    )
    {
        this.Id = id;
        this.Host = host;
        this.Name = name;
    }
}