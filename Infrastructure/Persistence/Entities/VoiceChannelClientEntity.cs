using Domain.Aggregates.Client;
using Domain.Aggregates.User;

namespace Infrastructure.Persistence.Entities;

public class VoiceChannelClientEntity
{
    public Guid VoiceChannelId { get; set; }
    public ClientId ClientId { get; set; } = null!;
    public UserId UserId { get; set; } = null!;
    
    public VoiceChannelEntity VoiceChannel { get; set; } = null!;
}