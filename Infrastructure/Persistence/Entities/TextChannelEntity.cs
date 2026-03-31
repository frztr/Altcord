namespace Infrastructure.Persistence.Entities;

public class TextChannelEntity : ChannelEntity
{
    public ICollection<TextChannelAllowedUserEntity> AllowedUsers { get; set; } = new List<TextChannelAllowedUserEntity>();
}