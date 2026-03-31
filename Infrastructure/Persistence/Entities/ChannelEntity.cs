using Domain.Aggregates.Server;

namespace Infrastructure.Persistence.Entities;

public abstract class ChannelEntity
{ 
    public Guid Id { get; set; }
    public ServerId ServerId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public bool IsPrivate { get; set; }
    
    public ServerEntity Server { get; set; } = null!;
}