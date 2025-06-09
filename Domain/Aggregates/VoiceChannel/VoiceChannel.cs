using Domain.Aggregates.ChatAggregate;
using Domain.Aggregates.ClientAggregate;
using Domain.Aggregates.ServerAggregate;
using Domain.Aggregates.UserAggregate;
using Domain.Aggregates.VoiceChatAggregate;
using Domain.Events;

namespace Domain.Aggregates.VoiceChannelAggregate;

public class VoiceChannelId : AbstractIdentity<Guid>
{
    public VoiceChannelId(Guid id) : base(id)
    {
    }
}
public class VoiceChannel
{
    public VoiceChannelId Id { get; set; }
    public string Name { get; set; }

    public ChatId ChatId { get; set; }

    public VoiceChatId VoiceChatId { get; set; }

    public bool isPrivate { get; set; } = false;

    public List<UserId> AllowedUsers { get; set; }

    public ServerId ServerId { get; set; }

    public VoiceChannel(
        VoiceChannelId id,
        string name,
        ChatId chatId,
        VoiceChatId voiceChatId,
        ServerId serverId
    )
    {
        this.Id = id;
        this.Name = name;
        this.ChatId = chatId;
        this.VoiceChatId = voiceChatId;
        this.ServerId = serverId;
    }

    public void Connect(Client client)
    {
        if (isPrivate && !AllowedUsers.Contains(client.UserId))
            throw new Exception("Данный пользователь не может подключиться к этому каналу.");
        DomainEventPublisher.Run(new VoiceChannelUserConnectedEvent(
            this.Id,
            client.Id
        ));
    }

    public void Disconnect(Client client)
    {
        DomainEventPublisher.Run(new VoiceChannelUserDisconnectedEvent(
            this.Id,
            client.Id
        ));
    }
}