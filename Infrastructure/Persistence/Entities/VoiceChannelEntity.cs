namespace Infrastructure.Persistence.Entities;

public class VoiceChannelEntity : ChannelEntity
{
    public ICollection<VoiceChannelAllowedUserEntity> AllowedUsers { get; set; } = new List<VoiceChannelAllowedUserEntity>();
    public ICollection<VoiceChannelClientEntity> ActiveClients { get; set; } = new List<VoiceChannelClientEntity>();
}