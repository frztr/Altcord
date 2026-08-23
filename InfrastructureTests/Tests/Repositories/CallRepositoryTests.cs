using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Dialogue;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Testing.Fixtures;

namespace InfrastructureTests.Tests.Repositories;

public sealed class CallRepositoryTests(PostgresFixture postgresFixture) : RepositoryTestBase(postgresFixture)
{
    private ICallRepository CallRepository => Get<ICallRepository>();
    private IRoomRepository RoomRepository => Get<IRoomRepository>();

    [Fact]
    public void AddThenFindByIdRoundTripsRoomRef()
    {
        User u1 = SeedUser("a");
        User u2 = SeedUser("b");
        DialogueId dialogueId = new DialogueId(Guid.NewGuid());
        RoomRepository.Add(Dialogue.Create(dialogueId, u1.Id, u2.Id, null).Value);
        CallId id = CallRepository.GetNextId();
        Call call = Call.Create(id, CallStatus.Idle, dialogueId).Value;
        CallRepository.Add(call);
        Call? loaded = CallRepository.FindById(id);
        Assert.NotNull(loaded);
        Assert.Equal(dialogueId.Value, loaded!.RoomId.Value);
        Assert.Equal(CallStatus.Idle, loaded.CallStatus);
    }

    [Fact]
    public void FindByIdUnknownReturnsNull() =>
        Assert.Null(CallRepository.FindById(new CallId(Guid.NewGuid())));

    [Fact]
    public void GetByIdUnknownThrows()
    {
        var ex = Assert.Throws<EntityNotFoundException>(() => CallRepository.GetById(new CallId(Guid.NewGuid())));
        Assert.Equal(typeof(Call), ex.EntityType);
    }

    [Fact]
    public void GetAllByIdReturnsCalls()
    {
        DialogueId d1 = new DialogueId(Guid.NewGuid());
        DialogueId d2 = new DialogueId(Guid.NewGuid());
        RoomRepository.Add(Dialogue.Create(d1, SeedUser("c1").Id, SeedUser("c2").Id, null).Value);
        RoomRepository.Add(Dialogue.Create(d2, SeedUser("c3").Id, SeedUser("c4").Id, null).Value);
        CallId id1 = CallRepository.GetNextId();
        CallId id2 = CallRepository.GetNextId();
        CallRepository.Add(Call.Create(id1, CallStatus.Idle, d1).Value);
        CallRepository.Add(Call.Create(id2, CallStatus.Idle, d2).Value);
        List<Call> list = CallRepository.GetAllById([id1, id2]).ToList();
        Assert.Equal(2, list.Count);
        Assert.All(list, call => Assert.Equal(CallStatus.Idle, call.CallStatus));
    }

    [Fact]
    public void SaveUpdatesStatusAfterBegin()
    {
        User u1 = SeedUser("x");
        User u2 = SeedUser("y");
        DialogueId d = new DialogueId(Guid.NewGuid());
        RoomRepository.Add(Dialogue.Create(d, u1.Id, u2.Id, null).Value);
        Call call = Call.Create(CallRepository.GetNextId(), CallStatus.Idle, d).Value;
        CallRepository.Add(call);
        Assert.True(call.Begin().IsSuccess);
        CallRepository.Save(call);
        Assert.Equal(CallStatus.Active, CallRepository.GetById(call.Id).CallStatus);
    }

    [Fact]
    public void DeleteRemovesCall()
    {
        User u1 = SeedUser("p");
        User u2 = SeedUser("q");
        DialogueId d = new DialogueId(Guid.NewGuid());
        RoomRepository.Add(Dialogue.Create(d, u1.Id, u2.Id, null).Value);
        Call call = Call.Create(CallRepository.GetNextId(), CallStatus.Idle, d).Value;
        CallRepository.Add(call);
        CallRepository.Delete(call);
        Assert.Null(CallRepository.FindById(call.Id));
    }

    [Fact]
    public void DeleteMissingIsNoop()
    {
        User u1 = SeedUser();
        DialogueId d = new DialogueId(Guid.NewGuid());
        RoomRepository.Add(Dialogue.Create(d, u1.Id, SeedUser("z").Id, null).Value);
        CallRepository.Delete(Call.Create(new CallId(Guid.NewGuid()), CallStatus.Idle, d).Value);
    }

    [Fact]
    public void SaveUnknownThrows()
    {
        User u1 = SeedUser();
        User u2 = SeedUser();
        DialogueId d = new DialogueId(Guid.NewGuid());
        RoomRepository.Add(Dialogue.Create(d, u1.Id, u2.Id, null).Value);
        Assert.Throws<EntityNotFoundException>(() =>
            CallRepository.Save(Call.Create(new CallId(Guid.NewGuid()), CallStatus.Idle, d).Value));
    }
}