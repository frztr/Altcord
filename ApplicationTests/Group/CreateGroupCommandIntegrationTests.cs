using ApplicationLayer.Auth;
using ApplicationLayer.Group.Create;
using Domain.Aggregates.User;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Testing.Fixtures;

namespace ApplicationTests.Group;

public sealed class CreateGroupCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    [Fact]
    public async Task MediatorCreatesGroupAndAddsActorIfMissingFromRequest()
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
        Result<CreateGroupResultDto> result = await Mediator.Send(
            new CreateGroupCommand([memberA.Value, memberB.Value]),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Guid groupId = result.Value.GroupId;
        GroupEntity? group = await Db.Groups
            .FirstOrDefaultAsync(x => x.Id == groupId, TestContext.Current.CancellationToken);
        Assert.NotNull(group);
        List<UserId> persistedMembers = await Db.Set<GroupUserEntity>()
            .Where(x => x.GroupId == groupId)
            .Select(x => x.UserId)
            .ToListAsync(TestContext.Current.CancellationToken);
        Assert.Equal(3, persistedMembers.Count);
        Assert.Contains(actorId, persistedMembers);
        Assert.Contains(memberA, persistedMembers);
        Assert.Contains(memberB, persistedMembers);
        Assert.Equal(3, result.Value.Members.Count);
        Assert.Contains(result.Value.Members, x => x.Id == actorId.Value && x.Name == "actor");
        Assert.Contains(result.Value.Members, x => x.Id == memberA.Value && x.Name == "a");
        Assert.Contains(result.Value.Members, x => x.Id == memberB.Value && x.Name == "b");
    }
    
    [Fact]
    public async Task MediatorReturnsFailureWhenGroupHasLessThanTwoMembers()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<CreateGroupResultDto> result = await Mediator.Send(
            new CreateGroupCommand([]),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Группа должна содержать как минимум 2 участников.", result.Error);
    }
    
    [Fact]
    public async Task MediatorReturnsFailureWhenAtLeastOneRequestedUserNotFound()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId existing = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = existing, Name = "existing", Avatar = string.Empty });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<CreateGroupResultDto> result = await Mediator.Send(
            new CreateGroupCommand([existing.Value, Guid.NewGuid()]),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
        Assert.Equal("Один или несколько пользователей не найдены.", result.Error);
    }
    
    [Fact]
    public async Task MediatorDeduplicatesUsersInRequestAndReturnsDistinctMembers()
    {
        UserId actorId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId memberA = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = memberA, Name = "a", Avatar = string.Empty });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result<CreateGroupResultDto> result = await Mediator.Send(
            new CreateGroupCommand([memberA.Value, memberA.Value, actorId.Value]),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Guid groupId = result.Value.GroupId;
        List<UserId> persistedMembers = await Db.Set<GroupUserEntity>()
            .Where(x => x.GroupId == groupId)
            .Select(x => x.UserId)
            .ToListAsync(TestContext.Current.CancellationToken);
        Assert.Equal(2, persistedMembers.Count);
        Assert.Contains(actorId, persistedMembers);
        Assert.Contains(memberA, persistedMembers);
        Assert.Equal(2, result.Value.Members.Count);
        Assert.Equal(2, result.Value.Members.Select(x => x.Id).Distinct().Count());
        Assert.Contains(result.Value.Members, x => x.Id == actorId.Value);
        Assert.Contains(result.Value.Members, x => x.Id == memberA.Value);
    }
}