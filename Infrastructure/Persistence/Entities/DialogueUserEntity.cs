using Domain.Aggregates.User;

namespace Infrastructure.Persistence.Entities;

public class DialogueUserEntity
{
    public Guid DialogueId { get; set; }
    public UserId UserId { get; set; } = null!;
    public DialogueEntity Dialogue { get; set; } = null!;
}