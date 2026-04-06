using Domain.Aggregates.User;

namespace Infrastructure.Persistence.Entities;

public class VoiceChannelAllowedUserEntity
{
    public Guid VoiceChannelId { get; set; }
    public UserId UserId { get; set; } = null!;
    
    public VoiceChannelEntity VoiceChannel { get; set; } = null!;
}