namespace Domain.Aggregates.User;

public record ConversationId
{
    public Guid Value { get; set; }
}
public class Conversation
{
    public ConversationId conversationId { get; set; }
}