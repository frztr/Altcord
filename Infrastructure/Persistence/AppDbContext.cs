using Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<ServerEntity> Servers => Set<ServerEntity>();
    public DbSet<TextChannelEntity> TextChannels => Set<TextChannelEntity>();
    public DbSet<VoiceChannelEntity> VoiceChannels => Set<VoiceChannelEntity>();
    public DbSet<ClientEntity> Clients => Set<ClientEntity>();
    public DbSet<DialogueEntity> Dialogues => Set<DialogueEntity>();
    public DbSet<GroupEntity> Groups => Set<GroupEntity>();
    public DbSet<CallEntity> Calls => Set<CallEntity>();
    public DbSet<MessageEntity> Messages => Set<MessageEntity>();
    public DbSet<InviteLinkEntity> InviteLinks => Set<InviteLinkEntity>();
    public DbSet<UserCredentialsEntity> UserCredentials => Set<UserCredentialsEntity>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        modelBuilder.ConfigureUser();
        modelBuilder.ConfigureServer();
        modelBuilder.ConfigureChannel();
        modelBuilder.ConfigureClient();
        modelBuilder.ConfigureRoom();
        modelBuilder.ConfigureCall();
        modelBuilder.ConfigureMessage();
        modelBuilder.ConfigureInviteLink();
        modelBuilder.ConfigureOwnedRefs();
        modelBuilder.ConfigureAuth();
    }
}