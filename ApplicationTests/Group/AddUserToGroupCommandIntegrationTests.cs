using ApplicationLayer.Auth;
using ApplicationLayer.Group.AddUser;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Testing.Fixtures;

namespace ApplicationTests.Group;

public sealed class AddUserToGroupCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    [Fact]
    public async Task MediatorAddsUserToGroup()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId memberA = new(Guid.NewGuid());
        UserId newMember = new(Guid.NewGuid());
        Guid groupId = Guid.NewGuid();
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = memberA, Name = "a", Avatar = string.Empty },
            new UserEntity { Id = newMember, Name = "new", Avatar = string.Empty });
        Db.Groups.Add(new GroupEntity
        {
            Id = groupId,
            ActiveCallId = null,
            Users =
            [
                new GroupUserEntity { GroupId = groupId, UserId = actorId },
                new GroupUserEntity { GroupId = groupId, UserId = memberA }
            ]
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new AddUserToGroupCommand(groupId, newMember.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        List<UserId> memberIds = await Db.Set<GroupUserEntity>()
            .Where(x => x.GroupId == groupId)
            .Select(x => x.UserId)
            .ToListAsync(TestContext.Current.CancellationToken);
        Assert.Equal(3, memberIds.Count);
        Assert.Contains(newMember, memberIds);
    }
    
    [Fact]
    public async Task MediatorReturnsFailureWhenActorNotInGroup()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId memberA = new(Guid.NewGuid());
        UserId newMember = new(Guid.NewGuid());
        Guid groupId = Guid.NewGuid();
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = memberA, Name = "a", Avatar = string.Empty },
            new UserEntity { Id = newMember, Name = "new", Avatar = string.Empty });
        Db.Groups.Add(new GroupEntity
        {
            Id = groupId,
            ActiveCallId = null,
            Users = [new GroupUserEntity { GroupId = groupId, UserId = memberA }]
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new AddUserToGroupCommand(groupId, newMember.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Только участник группы может добавлять пользователей.", result.Error);
    }
    
    [Fact]
    public async Task MediatorThrowsWhenGroupDoesNotExist()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId newMember = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = newMember, Name = "new", Avatar = string.Empty });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Guid missingGroupId = Guid.NewGuid();
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Mediator.Send(
            new AddUserToGroupCommand(missingGroupId, newMember.Value),
            TestContext.Current.CancellationToken));
    }
}
