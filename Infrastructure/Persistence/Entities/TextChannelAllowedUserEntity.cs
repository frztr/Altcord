using Domain.Aggregates.User;

namespace Infrastructure.Persistence.Entities;

public class TextChannelAllowedUserEntity
{
    public Guid TextChannelId { get; set; }
    public UserId UserId { get; set; } = null!;
    
    public TextChannelEntity TextChannel { get; set; } = null!;
}