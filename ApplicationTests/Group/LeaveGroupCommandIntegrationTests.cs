using ApplicationLayer.Auth;
using ApplicationLayer.Group.Create;
using ApplicationLayer.Group.Leave;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Testing.Fixtures;

namespace ApplicationTests.Group;

public sealed class LeaveGroupCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    [Fact]
    public async Task MediatorRemovesActorFromGroupWhenOthersRemain()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId memberA = new(Guid.NewGuid());
        UserId memberB = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = memberA, Name = "a", Avatar = string.Empty },
            new UserEntity { Id = memberB, Name = "b", Avatar = string.Empty });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<CreateGroupResultDto> createResult = await Mediator.Send(
            new CreateGroupCommand([memberA.Value, memberB.Value]),
            TestContext.Current.CancellationToken);
        Assert.True(createResult.IsSuccess);
        Guid groupId = createResult.Value.GroupId;
        Result leaveResult = await Mediator.Send(
            new LeaveGroupCommand(groupId),
            TestContext.Current.CancellationToken);
        Assert.True(leaveResult.IsSuccess);
        List<UserId> memberIds = await Db.Set<GroupUserEntity>()
            .Where(x => x.GroupId == groupId)
            .Select(x => x.UserId)
            .ToListAsync(TestContext.Current.CancellationToken);
        Assert.Equal(2, memberIds.Count);
        Assert.DoesNotContain(actorId, memberIds);
        Assert.Contains(memberA, memberIds);
        Assert.Contains(memberB, memberIds);
    }
    [Fact]
    public async Task MediatorReturnsFailureWhenActorNotInGroup()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId memberA = new(Guid.NewGuid());
        UserId memberB = new(Guid.NewGuid());
        Guid groupId = Guid.NewGuid();
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = memberA, Name = "a", Avatar = string.Empty },
            new UserEntity { Id = memberB, Name = "b", Avatar = string.Empty });
        Db.Groups.Add(new GroupEntity
        {
            Id = groupId,
            ActiveCallId = null,
            Users =
            [
                new GroupUserEntity { GroupId = groupId, UserId = memberA },
                new GroupUserEntity { GroupId = groupId, UserId = memberB }
            ]
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result leaveResult = await Mediator.Send(
            new LeaveGroupCommand(groupId),
            TestContext.Current.CancellationToken);
        Assert.True(leaveResult.IsFailure);
        Assert.Equal("Пользователь не находится в данной группе.", leaveResult.Error);
    }
    [Fact]
    public async Task MediatorDeletesGroupWhenActorWasLastMember()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        Guid groupId = Guid.NewGuid();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        Db.Groups.Add(new GroupEntity
        {
            Id = groupId,
            ActiveCallId = null,
            Users = [new GroupUserEntity { GroupId = groupId, UserId = actorId }]
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result leaveResult = await Mediator.Send(
            new LeaveGroupCommand(groupId),
            TestContext.Current.CancellationToken);
        Assert.True(leaveResult.IsSuccess);
        GroupEntity? persisted = await Db.Groups
            .FirstOrDefaultAsync(x => x.Id == groupId, TestContext.Current.CancellationToken);
        Assert.Null(persisted);
    }
    [Fact]
    public async Task MediatorThrowsWhenGroupDoesNotExist()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Guid missingGroupId = Guid.NewGuid();
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Mediator.Send(
            new LeaveGroupCommand(missingGroupId),
            TestContext.Current.CancellationToken));
    }
}