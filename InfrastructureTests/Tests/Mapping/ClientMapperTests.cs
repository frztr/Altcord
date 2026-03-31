using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;

namespace InfrastructureTests.Tests.Mapping;

public sealed class ClientMapperTests
{
    private readonly ClientMapper _mapper = new();

    [Fact]
    public void ToEntityMapsVoiceChannelKind()
    {
        Client client = Client.Create(
            new ClientId(Guid.NewGuid()),
            new UserId(Guid.NewGuid()),
            new VoiceChannelId(Guid.NewGuid())
        ).Value;
        ClientEntity entity = _mapper.ToEntity(client);
        Assert.Equal(client.Id, entity.Id);
        Assert.Equal(client.UserId, entity.UserId);
        Assert.Equal(VoiceChatKindEntity.VoiceChannel, entity.CurrentVoiceChatKind);
        Assert.Equal(client.VoiceChatId!.Value, entity.CurrentVoiceChatId);
    }

    [Fact]
    public void ToDomainMapsCallKind()
    {
        CallId callId = new CallId(Guid.NewGuid());
        ClientEntity entity = new ClientEntity
        {
            Id = new ClientId(Guid.NewGuid()),
            UserId = new UserId(Guid.NewGuid()),
            CurrentVoiceChatKind = VoiceChatKindEntity.Call,
            CurrentVoiceChatId = callId.Value
        };
        Client domain = _mapper.ToDomain(entity);
        Assert.IsType<CallId>(domain.VoiceChatId);
        Assert.Equal(callId.Value, domain.VoiceChatId!.Value);
        Assert.Equal(domain.UserId, entity.UserId);
        Assert.Equal(domain.Id, entity.Id);
        Assert.Equal(domain.VoiceChatId.Value, entity.CurrentVoiceChatId);
    }

    [Fact]
    public void ApplyToTrackedUpdatesVoiceChatFields()
    {
        ClientEntity tracked = new ClientEntity
        {
            Id = new ClientId(Guid.NewGuid()),
            UserId = new UserId(Guid.NewGuid()),
            CurrentVoiceChatKind = VoiceChatKindEntity.None,
            CurrentVoiceChatId = null
        };
        Client domain = Client.Create(
            tracked.Id,
            new UserId(Guid.NewGuid()),
            new VoiceChannelId(Guid.NewGuid())
        ).Value;
        _mapper.ApplyToTracked(domain, tracked);
        Assert.Equal(domain.UserId, tracked.UserId);
        Assert.Equal(VoiceChatKindEntity.VoiceChannel, tracked.CurrentVoiceChatKind);
        Assert.Equal(domain.VoiceChatId!.Value, tracked.CurrentVoiceChatId);
    }
}