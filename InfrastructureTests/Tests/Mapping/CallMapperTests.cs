using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Dialogue;
using Domain.Aggregates.Group;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;

namespace InfrastructureTests.Tests.Mapping;

public sealed class CallMapperTests
{
    private readonly CallMapper _mapper = new();

    [Fact]
    public void ToEntityMapsRoomRef()
    {
        DialogueId roomId = new DialogueId(Guid.NewGuid());
        Call call = Call.Create(
            new CallId(Guid.NewGuid()),
            CallStatus.Active,
            roomId,
            DateTime.UtcNow.AddMinutes(-1),
            null
        ).Value;
        CallEntity entity = _mapper.ToEntity(call);
        Assert.Equal(call.Id, entity.Id);
        Assert.Equal(CallStatus.Active, entity.Status);
        Assert.Equal(roomId.Value, entity.RoomRef.RoomId);
        Assert.Equal(RoomKindEntity.Dialogue, entity.RoomRef.RoomKind);
    }

    [Fact]
    public void ApplyToTrackedUpdatesFields()
    {
        CallId id = new CallId(Guid.NewGuid());
        GroupId roomId = new GroupId(Guid.NewGuid());
        Call domain = Call.Create(
            id,
            CallStatus.Ended,
            roomId,
            DateTime.UtcNow.AddMinutes(-10),
            DateTime.UtcNow
        ).Value;
        CallEntity tracked = new CallEntity
        {
            Id = id,
            Status = CallStatus.Idle,
            DateTimeBegan = null,
            DateTimeEnd = null,
            RoomRef = new RoomRefEntity
            {
                RoomId = Guid.NewGuid(),
                RoomKind = RoomKindEntity.Dialogue
            }
        };
        _mapper.ApplyToTracked(domain, tracked);
        Assert.Equal(CallStatus.Ended, tracked.Status);
        Assert.Equal(roomId.Value, tracked.RoomRef.RoomId);
        Assert.Equal(RoomKindEntity.Group, tracked.RoomRef.RoomKind);
        Assert.Equal(domain.DateTimeBegan, tracked.DateTimeBegan);
        Assert.Equal(domain.DateTimeEnd, tracked.DateTimeEnd);
    }
}