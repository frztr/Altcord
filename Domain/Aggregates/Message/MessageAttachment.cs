namespace Domain.Aggregates.MessageAggregate;

public enum MessageAttachmentType
{
    IMAGE,
    FILE
}

public class MessageAttachment
{
    public MessageAttachmentType Type { get; set; }

    public string Src { get; set; }

    public double Size { get; set; }
}