using Domain.Aggregates.Server;
using Domain.Aggregates.User;

namespace Infrastructure.Persistence.Entities;

public class ServerEntity
{
    public ServerId Id { get; set; } = null!;
    public UserId OwnerUserId { get; set; } = null!;
    public string Name { get; set; } = null!;
    
    public ICollection<TextChannelEntity> TextChannels { get; set; } = new List<TextChannelEntity>();
    public ICollection<VoiceChannelEntity> VoiceChannels { get; set; } = new List<VoiceChannelEntity>();
    
    public ICollection<UserEntity> Users { get; set; } = new List<UserEntity>();
}