using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Dialogue;
using Domain.Aggregates.Group;
using Domain.Aggregates.Room;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Testing.Fixtures;

namespace InfrastructureTests.Tests.Repositories;

public sealed class RoomRepositoryTests(PostgresFixture postgresFixture) : RepositoryTestBase(postgresFixture)
{
    private IRoomRepository RoomRepository => Get<IRoomRepository>();

    [Fact]
    public void GetNextIdThrows()
    {
        Assert.Throws<NotSupportedException>(() => RoomRepository.GetNextId());
    }

    [Fact]
    public void DialogueAddFindByIdRoundTrips()
    {
        User u1 = SeedUser("u1");
        User u2 = SeedUser("u2");
        DialogueId id = new DialogueId(Guid.NewGuid());
        Dialogue dialogue = Dialogue.Create(id, u1.Id, u2.Id, activeCall: null).Value;
        RoomRepository.Add(dialogue);
        IRoom? loaded = RoomRepository.FindById(id);
        Assert.NotNull(loaded);
        Assert.Equal(2, loaded!.Users.Count);
        Assert.Equal([u1.Id, u2.Id], loaded.Users);
    }

    [Fact]
    public void GroupAddFindByIdRoundTrips()
    {
        User u1 = SeedUser();
        GroupId id = new GroupId(Guid.NewGuid());
        Group group = Group.Create(id, [u1.Id], activeCall: null).Value;
        RoomRepository.Add(group);
        IRoom? loaded = RoomRepository.FindById(id);
        Assert.NotNull(loaded);
        Assert.Single(loaded!.Users);
    }

    [Fact]
    public void FindByIdUnknownDialogueReturnsNull() =>
        Assert.Null(RoomRepository.FindById(new DialogueId(Guid.NewGuid())));

    [Fact]
    public void GetByIdUnknownThrowsEntityNotFoundException()
    {
        EntityNotFoundException ex =
            Assert.Throws<EntityNotFoundException>(() => RoomRepository.GetById(new DialogueId(Guid.NewGuid())));
        Assert.Equal(typeof(IRoom), ex.EntityType);
    }

    [Fact]
    public void GetAllByIdReturnsDialogues()
    {
        User u1 = SeedUser("r1a");
        User u2 = SeedUser("r1b");
        User u3 = SeedUser("r2a");
        User u4 = SeedUser("r2b");
        DialogueId d1 = new DialogueId(Guid.NewGuid());
        DialogueId d2 = new DialogueId(Guid.NewGuid());
        RoomRepository.Add(Dialogue.Create(d1, u1.Id, u2.Id, null).Value);
        RoomRepository.Add(Dialogue.Create(d2, u3.Id, u4.Id, null).Value);
        var list = RoomRepository.GetAllById([d1, d2]).ToList();
        Assert.Equal(2, list.Count);
    }

    [Fact]
    public void DeleteRemovesDialogue()
    {
        User u1 = SeedUser("d1");
        User u2 = SeedUser("d2");
        DialogueId id = new DialogueId(Guid.NewGuid());
        Dialogue dialogue = Dialogue.Create(id, u1.Id, u2.Id, null).Value;
        RoomRepository.Add(dialogue);
        Assert.NotNull(RoomRepository.FindById(id));
        RoomRepository.Delete(dialogue);
        Assert.Null(RoomRepository.FindById(id));
    }

    [Fact]
    public void DeleteRemovesGroup()
    {
        User u1 = SeedUser();
        GroupId id = new GroupId(Guid.NewGuid());
        Group group = Group.Create(id, new List<UserId> { u1.Id }, null).Value;
        RoomRepository.Add(group);
        Assert.NotNull(RoomRepository.FindById(id));
        RoomRepository.Delete(group);
        Assert.Null(RoomRepository.FindById(id));
    }

    [Fact]
    public void SaveGroupAddsUser()
    {
        User u1 = SeedUser("g1");
        User u2 = SeedUser("g2");
        GroupId id = RoomRepository.GetNextGroupId();

        Group group = Group.Create(id, [u1.Id], null).Value;

        RoomRepository.Add(group);

        Assert.True(group.AddUser(u2).IsSuccess);

        RoomRepository.Save(group);
        Group? loaded = RoomRepository.FindById(id) as Group;

        Assert.NotNull(loaded);

        Assert.Equal(2, loaded!.Users.Count);
    }

    [Fact]
    public void SaveDialogueAddsUser()
    {
        User u1 = SeedUser("g1");
        User u2 = SeedUser("g2");
        DialogueId id2 = RoomRepository.GetNextDialogueId();
        CallId callId = new CallId(Guid.NewGuid());
        Dialogue dialogue = Dialogue.Create(id2, u1.Id, u2.Id, null).Value;
        RoomRepository.Add(dialogue);
        dialogue.ActiveCallId = Call.Create(callId, CallStatus.Active, dialogue.Id, DateTime.UtcNow, null).Value.Id;
        RoomRepository.Save(dialogue);
        Dialogue? loadedDialogue = RoomRepository.FindById(dialogue.Id) as Dialogue;
        Assert.NotNull(loadedDialogue);
        Assert.Equal(callId, loadedDialogue!.ActiveCallId);
    }
    
    [Fact]
    public void FindRoomByGuidReturnsGroupWhenGroupExists()
    {
        User u1 = SeedUser();
        GroupId id = new GroupId(Guid.NewGuid());
        Group group = Group.Create(id, [u1.Id], activeCall: null).Value;
        RoomRepository.Add(group);
        IRoom? found = RoomRepository.FindRoomByGuid(id.Value);
        Assert.NotNull(found);
        Assert.IsType<Group>(found);
        Assert.Equal(id.Value, found!.Id.Value);
    }
    
    [Fact]
    public void FindRoomByGuidReturnsDialogueWhenDialogueExistsAndNoGroupWithSameGuid()
    {
        User u1 = SeedUser("a");
        User u2 = SeedUser("b");
        DialogueId id = new DialogueId(Guid.NewGuid());
        RoomRepository.Add(Dialogue.Create(id, u1.Id, u2.Id, null).Value);
        IRoom? found = RoomRepository.FindRoomByGuid(id.Value);
        Assert.NotNull(found);
        Assert.IsType<Dialogue>(found);
    }
    
    [Fact]
    public void FindRoomByGuidReturnsNullForUnknownGuid() =>
        Assert.Null(RoomRepository.FindRoomByGuid(Guid.NewGuid()));
}