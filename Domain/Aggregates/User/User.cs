namespace Domain.Aggregates.User;

public record UserId
{
    public Guid Value { get; set; }
}
public class User
{
    public UserId userId { get; set; }

    public string Name { get; set; }

    public List<UserId> Friends { get; set; }

    public string Avatar { get; set; }

    public List<Conversation> Conversations { get; set; }
}