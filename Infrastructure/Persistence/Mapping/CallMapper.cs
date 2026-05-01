using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Infrastructure.Persistence.Entities;

namespace Infrastructure.Persistence.Mapping;

public sealed class CallMapper : IEntityMapper<Call, CallEntity>
{
    public CallEntity ToEntity(Call domain)
    {
        var (roomId, roomKind) = PersistenceIdResolver.ToRoomRef(domain.RoomId);
        var entity = new CallEntity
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

        var voiceChat = (Domain.Entities.VoiceChat.IVoiceChat)domain;
        entity.Clients = voiceChat.Clients
            .Select(c => new CallClientEntity
            {
                CallId = domain.Id,
                ClientId = c.ClientId.Value,
                UserId = c.UserId.Value
            })
            .ToList();
        return entity;
    }

    public Call ToDomain(CallEntity entity)
    {
        var roomId = PersistenceIdResolver.ToRoomId(entity.RoomRef.RoomId, entity.RoomRef.RoomKind);
        

        var call = Call.Create(
            entity.Id,
            entity.Status,
            roomId,
            entity.DateTimeBegan,
            entity.DateTimeEnd,
            entity.Clients.Select(cc => Client
                .Create(
                    new ClientId(cc.ClientId),
                    new Domain.Aggregates.User.UserId(cc.UserId),
                    entity.Id
                )
                .UnwrapOrThrow("Client")).ToList()
        ).UnwrapOrThrow("Call");


        return call;
    }

    public void ApplyToTracked(Call domain, CallEntity tracked)
    {
        var mapped = ToEntity(domain);
        tracked.Status = mapped.Status;
        tracked.DateTimeBegan = mapped.DateTimeBegan;
        tracked.DateTimeEnd = mapped.DateTimeEnd;
        tracked.RoomRef = mapped.RoomRef;
        
        tracked.Clients.Clear();
        foreach (var c in mapped.Clients)
            tracked.Clients.Add(c);
    }
}