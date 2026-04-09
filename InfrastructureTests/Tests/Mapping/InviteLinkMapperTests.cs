using Domain.Aggregates.InviteLink;
using Domain.Aggregates.Server;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;

namespace InfrastructureTests.Tests.Mapping;

public sealed class InviteLinkMapperTests
{
    private readonly InviteLinkMapper _mapper = new();

    [Fact]
    public void ToEntityMapsAllFields()
    {
        InviteLinkId id = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        DateTime expires = DateTime.UtcNow.AddHours(3);
        InviteLink domain = InviteLink.Create(id, serverId, expires).Value;
        InviteLinkEntity entity = _mapper.ToEntity(domain);
        Assert.Equal(id, entity.Id);
        Assert.Equal(serverId, entity.ServerId);
        Assert.Equal(expires, entity.Expired);
    }

    [Fact]
    public void ToDomainMapsAllFields()
    {
        InviteLinkId id = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        DateTime expires = DateTime.UtcNow.AddDays(1);
        InviteLinkEntity entity = new()
        {
            Id = id,
            ServerId = serverId,
            Expired = expires
        };
        InviteLink domain = _mapper.ToDomain(entity);
        Assert.Equal(id, domain.Id);
        Assert.Equal(serverId, domain.ServerId);
        Assert.Equal(expires, domain.Expired);
    }

    [Fact]
    public void ToDomainSupportsNullExpiration()
    {
        InviteLinkId id = new(Guid.NewGuid());
        ServerId serverId = new(Guid.NewGuid());
        InviteLinkEntity entity = new()
        {
            Id = id,
            ServerId = serverId,
            Expired = null
        };
        InviteLink domain = _mapper.ToDomain(entity);
        Assert.Equal(id, domain.Id);
        Assert.Equal(serverId, domain.ServerId);
        Assert.Null(domain.Expired);
    }
}