using Domain.Aggregates.CallAggregate;
using Infrastructure.Persistence.Entities;

namespace Infrastructure.Persistence.Mapping;

public sealed class CallMapper : IEntityMapper<Call, CallEntity>
{
    public CallEntity ToEntity(Call domain)
    {
        var (roomId, roomKind) = PersistenceIdResolver.ToRoomRef(domain.RoomId);
        return new CallEntity
        {
            Id = domain.Id,
            Status = domain.CallStatus,
            DateTimeBegan = domain.DateTimeBegan,
            DateTimeEnd = domain.DateTimeEnd,
            RoomRef = new RoomRefEntity
            {
                RoomId = roomId,
                RoomKind = roomKind
            }
        };
    }
    public Call ToDomain(CallEntity entity)
    {
        var roomId = PersistenceIdResolver.ToRoomId(entity.RoomRef.RoomId, entity.RoomRef.RoomKind);
        return Call.Create(
            entity.Id,
            entity.Status,
            roomId,
            entity.DateTimeBegan,
            entity.DateTimeEnd
        ).UnwrapOrThrow("Call");
    }

    public void ApplyToTracked(Call domain, CallEntity tracked)
    {
        var mapped = ToEntity(domain);
        tracked.Status = mapped.Status;
        tracked.DateTimeBegan = mapped.DateTimeBegan;
        tracked.DateTimeEnd = mapped.DateTimeEnd;
        tracked.RoomRef = mapped.RoomRef;
    }
}