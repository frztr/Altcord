using Domain.Aggregates.MessageAggregate;
using Domain.Aggregates.UserAggregate;
using Domain.Events;

namespace Domain.Aggregates.ChatAggregate;

public class ChatId : AbstractIdentity<Guid>
{
    public ChatId(Guid id) : base(id)
    {
    }
}

public class Chat
{
    public Chat(ChatId Id)
    {
        this.Id = Id;
    }
    public ChatId Id { get; set; }

    public bool IsDeleted { get; set; } = false;


    public void SendMessage(Chat chat, UserId from, string text = "", List<MessageAttachment> attachments = null)
    {

        var messageEvents = new List<MessageSentEvent>();
        if (text == "" && (attachments == null || attachments.Count == 0))
            throw new Exception("Сообщение не может быть пустым.");
        if (text != "")
        {
            MessageSentEvent _event = new MessageSentEvent(chat.Id, from, text);
            messageEvents.Add(_event);
        }
        if (attachments != null)
        {

            var images = attachments.Where(x => x.Type == MessageAttachmentType.IMAGE).ToList();
            var files = attachments.Where(x => x.Type == MessageAttachmentType.FILE).ToList();

            while (images.Count > 0)
            {
                var first_images = images.Take(10).ToList();
                first_images.ForEach(x => images.Remove(x));
                MessageSentEvent _event = new MessageSentEvent(chat.Id, from, first_images);
                messageEvents.Add(_event);
            }

            while (files.Count > 0)
            {
                var first_files = files.Take(5).ToList();
                first_files.ForEach(x => files.Remove(x));
                MessageSentEvent _event = new MessageSentEvent(chat.Id, from, first_files);
                messageEvents.Add(_event);
            }
        }
        messageEvents.ForEach(m =>
        {
            DomainEventPublisher.Run(m);
        });
    }

    public void Destroy()
    {
        IsDeleted = true;
        DomainEventPublisher.Run(
            new ChatDestroyEvent(
                this.Id
            )
        );
    }
}