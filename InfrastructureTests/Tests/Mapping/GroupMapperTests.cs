using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Group;
using Domain.Aggregates.User;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;

namespace InfrastructureTests.Tests.Mapping;

public sealed class GroupMapperTests
{
    private readonly GroupMapper _mapper = new();

    [Fact]
    public void ToEntityMapsUsers()
    {
        Group group = Group.Create(
            new GroupId(Guid.NewGuid()),
            [new UserId(Guid.NewGuid()), new UserId(Guid.NewGuid())],
            null
        ).Value;
        GroupEntity entity = _mapper.ToEntity(group);
        Assert.Equal(group.Id.Value, entity.Id);
        Assert.Equal(group.ActiveCallId, entity.ActiveCallId);
        Assert.Equal(2, entity.Users.Count);
    }

    [Fact]
    public void ToDomainMapsBack()
    {
        Guid id = Guid.NewGuid();
        UserId userOne = new UserId(Guid.NewGuid());
        UserId userTwo = new UserId(Guid.NewGuid());
        GroupEntity entity = new GroupEntity
        {
            Id = id,
            Users = new List<GroupUserEntity>
            {
                new() { GroupId = id, UserId = userOne },
                new() { GroupId = id, UserId = userTwo }
            }
        };
        Group domain = _mapper.ToDomain(entity);
        Assert.Equal(id, domain.Id.Value);
        Assert.Contains(userOne, domain.Users);
        Assert.Contains(userTwo, domain.Users);
    }
    
    [Fact]
    public void ApplyToTrackedUpdatesActiveCallAndUsers()
    {
        GroupId groupId = new GroupId(Guid.NewGuid());
        UserId oldUser = new UserId(Guid.NewGuid());
        UserId keepUser = new UserId(Guid.NewGuid());
        UserId addUser = new UserId(Guid.NewGuid());
        CallId callId = new CallId(Guid.NewGuid());
        Group domain = Group.Create(
            groupId,
            [keepUser, addUser],
            callId
        ).Value;
        GroupEntity tracked = new GroupEntity
        {
            Id = groupId.Value,
            ActiveCallId = null,
            Users = new List<GroupUserEntity>
            {
                new() { GroupId = groupId.Value, UserId = oldUser },
                new() { GroupId = groupId.Value, UserId = keepUser }
            }
        };
        _mapper.ApplyToTracked(domain, tracked);
        Assert.Equal(callId, tracked.ActiveCallId);
        Assert.Equal(2, tracked.Users.Count);
        Assert.Contains(tracked.Users, x => x.UserId.Equals(keepUser));
        Assert.Contains(tracked.Users, x => x.UserId.Equals(addUser));
        Assert.DoesNotContain(tracked.Users, x => x.UserId.Equals(oldUser));
    }
}