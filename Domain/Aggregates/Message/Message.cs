using Domain.Aggregates.ChatAggregate;
using Domain.Aggregates.UserAggregate;
using Domain.Events;

namespace Domain.Aggregates.MessageAggregate;

public class MessageId : AbstractIdentity<Message>
{
    public MessageId(Message id) : base(id)
    {
    }
}

public class Message
{
    public MessageId Id { get; set; }

    public DateTime DateTime { get; set; }

    public UserId From { get; set; }

    public string Text { get; set; }

    public List<MessageAttachment> Attachments { get; set; }

    public ChatId ChatId { get; set; }

    public bool IsDeleted { get; set; }

    public Message(ChatId chatId, UserId from, string text)
    {

        this.ChatId = chatId;
        this.From = from;
        this.Text = text;
        this.DateTime = DateTime.Now;
    }

    public Message(ChatId chatId, UserId from, List<MessageAttachment> attachments)
    {
        this.ChatId = chatId;
        this.From = from;
        this.Attachments = attachments;
        this.DateTime = DateTime.Now;
    }

    public void markAsDeleted()
    {
        if (IsDeleted)
            throw new Exception("Сообщение уже удалено.");
        this.IsDeleted = true;
        DomainEventPublisher.Run(
            new MessageDeletedEvent(this.Id)
        );
    }
}