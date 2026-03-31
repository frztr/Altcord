using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;

namespace InfrastructureTests.Tests.Mapping;

public sealed class ServerMapperTests
{
    private readonly ServerMapper _mapper = new();

    [Fact]
    public void ToEntityMapsScalarFields()
    {
        Server server = Server.Create(
            new ServerId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            "my-server"
        ).Value;
        ServerEntity entity = _mapper.ToEntity(server);
        Assert.Equal(server.Id, entity.Id);
        Assert.Equal(server.Owner, entity.OwnerUserId);
        Assert.Equal("my-server", entity.Name);
    }

    [Fact]
    public void ToDomainMapsChannelIdsFromNavigationCollections()
    {
        UserId ownerUserId = new UserId(Guid.NewGuid());
        ServerId serverId = new ServerId(Guid.NewGuid());
        Guid textChannelGuid = Guid.NewGuid();
        Guid voiceChannelGuid = Guid.NewGuid();
        ServerEntity entity = new ServerEntity
        {
            Id = serverId,
            OwnerUserId = ownerUserId,
            Name = "srv",
            TextChannels = new List<TextChannelEntity>
            {
                new()
                {
                    Id = textChannelGuid,
                    ServerId = serverId,
                    Name = "t1",
                    IsPrivate = false
                }
            },
            VoiceChannels = new List<VoiceChannelEntity>
            {
                new()
                {
                    Id = voiceChannelGuid,
                    ServerId = serverId,
                    Name = "v1",
                    IsPrivate = false
                }
            }
        };
        Server domain = _mapper.ToDomain(entity);
        Assert.Equal(domain.Id, entity.Id);
        Assert.Equal(domain.Name, entity.Name);
        Assert.Equal(domain.Owner, entity.OwnerUserId);
        Assert.Single(domain.TextChannels);
        Assert.Single(domain.VoiceChannels);
        Assert.Contains(new TextChannelId(textChannelGuid), domain.TextChannels);
        Assert.Contains(new VoiceChannelId(voiceChannelGuid), domain.VoiceChannels);
    }
    
    [Fact]
    public void ApplyToTrackedUpdatesScalarFields()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        UserId oldOwner = new UserId(Guid.NewGuid());
        UserId newOwner = new UserId(Guid.NewGuid());
        ServerEntity tracked = new ServerEntity
        {
            Id = serverId,
            OwnerUserId = oldOwner,
            Name = "old-name",
            TextChannels = new List<TextChannelEntity>(),
            VoiceChannels = new List<VoiceChannelEntity>()
        };
        Server domain = Server.Create(serverId, newOwner, "new-name").Value;
        _mapper.ApplyToTracked(domain, tracked);
        Assert.Equal(serverId, tracked.Id);
        Assert.Equal(newOwner, tracked.OwnerUserId);
        Assert.Equal("new-name", tracked.Name);
    }
}