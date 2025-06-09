using Domain.Aggregates.ChatAggregate;
using Domain.Aggregates.MessageAggregate;
using Domain.Aggregates.UserAggregate;
using Domain.Events;

namespace Domain.Aggregates.TextChannelAggregate;

public class TextChannelId : AbstractIdentity<Guid>
{
    public TextChannelId(Guid id) : base(id)
    {
    }
}
public class TextChannel
{
    public TextChannelId Id { get; set; }

    public string Name { get; set; }

    public ChatId ChatId { get; set; }

    public bool isPrivate { get; set; }

    public List<UserId> Users { get; set; }

    public TextChannel(
        TextChannelId id,
        string name,
        ChatId chatId
    )
    {
        this.Id = id;
        this.Name = name;
        this.ChatId = chatId;
    }

    public void SendMessage(User user, string text = "", List<MessageAttachment> attachments = null)
    {
        if (isPrivate && !Users.Contains(user.Id))
            throw new Exception("Пользователь не имеет права отправлять сообщения в данном канале.");
        DomainEventPublisher.Run(new TextChannelMessageSentEvent(
            this.Id,
            user.Id,
            text,
            attachments
        ));

    }
}