using Domain.Aggregates.Client;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;

namespace InfrastructureTests.Tests.Mapping;

public sealed class ChannelMapperTests
{
    private readonly ChannelMapper _mapper = new();

    [Fact]
    public void TextToEntityAndToDomainRoundTripCoreFields()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        TextChannel domain = TextChannel.Create(
            new TextChannelId(Guid.NewGuid()),
            "general",
            serverId,
            true,
            [new UserId(Guid.NewGuid()), new UserId(Guid.NewGuid())]
        ).Value;
        List<TextChannelAllowedUserEntity> allowed = domain.AllowedUsers
            .Select(x => new TextChannelAllowedUserEntity { TextChannelId = domain.Id.Value, UserId = x })
            .ToList();
        TextChannelEntity entity = _mapper.ToEntity(domain, allowed);
        TextChannel mappedBack = _mapper.ToDomain(entity);
        Assert.Equal(domain.Id.Value, entity.Id);
        Assert.Equal(domain.ServerId, entity.ServerId);
        Assert.Equal(domain.Name, entity.Name);
        Assert.Equal(domain.IsPrivate, entity.IsPrivate);
        Assert.Equal(2, entity.AllowedUsers.Count);
        Assert.Equal(domain.Id.Value, mappedBack.Id.Value);
        Assert.Equal(domain.ServerId, mappedBack.ServerId);
        Assert.Equal(domain.Name, mappedBack.Name);
        Assert.Equal(domain.IsPrivate, mappedBack.IsPrivate);
        Assert.Equal(2, mappedBack.AllowedUsers.Count);
    }

    [Fact]
    public void VoiceApplyToTrackedReplacesAllowedAndClients()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        Client clientOne = Client.Create(new ClientId(Guid.NewGuid()), new UserId(Guid.NewGuid())).Value;
        Client clientTwo = Client.Create(new ClientId(Guid.NewGuid()), new UserId(Guid.NewGuid())).Value;
        VoiceChannel domain = VoiceChannel.Create(
            new VoiceChannelId(Guid.NewGuid()),
            "voice",
            serverId,
            false,
            [clientOne.UserId, clientTwo.UserId],
            [clientOne, clientTwo]
        ).Value;
        VoiceChannelEntity tracked = new VoiceChannelEntity
        {
            Id = domain.Id.Value,
            ServerId = serverId,
            Name = "old",
            IsPrivate = true,
            AllowedUsers = new List<VoiceChannelAllowedUserEntity>
            {
                new()
                {
                    VoiceChannelId = domain.Id.Value,
                    UserId = new UserId(Guid.NewGuid())
                }
            },
            ActiveClients = new List<VoiceChannelClientEntity>()
        };
        _mapper.ApplyToTracked(domain, tracked);
        Assert.Equal("voice", tracked.Name);
        Assert.False(tracked.IsPrivate);
        Assert.Equal(2, tracked.AllowedUsers.Count);
        Assert.Equal(2, tracked.ActiveClients.Count);
    }
}