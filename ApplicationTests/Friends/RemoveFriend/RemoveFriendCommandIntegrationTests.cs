using ApplicationLayer.Auth;
using ApplicationLayer.Friends.RemoveFriend;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.Friends.RemoveFriend;

public sealed class RemoveFriendCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    [Fact]
    public async Task MediatorSendRemovesFriendshipBothWays()
    {
        UserId currentId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId otherId = new(Guid.NewGuid());
        UserEntity current = new()
        {
            Id = currentId,
            Name = "alice",
            Avatar = string.Empty,
            Friends =
            [
                new UserFriendEntity { UserId = currentId, FriendUserId = otherId }
            ]
        };
        UserEntity other = new()
        {
            Id = otherId,
            Name = "bob",
            Avatar = string.Empty,
            Friends =
            [
                new UserFriendEntity { UserId = otherId, FriendUserId = currentId }
            ]
        };
        Db.Users.AddRange(current, other);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new RemoveFriendCommand(otherId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        IUserRepository repo = GetService<IUserRepository>();
        User? from = repo.FindById(currentId);
        User? to = repo.FindById(otherId);
        Assert.NotNull(from);
        Assert.NotNull(to);
        Assert.DoesNotContain(otherId, from!.Friends);
        Assert.DoesNotContain(currentId, to!.Friends);
    }
    
    [Fact]
    public async Task MediatorSendReturnsFailureWhenNotFriends()
    {
        UserId currentId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId otherId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = currentId, Name = "a", Avatar = string.Empty },
            new UserEntity { Id = otherId, Name = "b", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new RemoveFriendCommand(otherId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
    }
    
    [Fact]
    public async Task MediatorSendThrowsWhenOtherUserMissing()
    {
        UserId currentId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId otherId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = currentId, Name = "solo", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(new RemoveFriendCommand(otherId.Value), TestContext.Current.CancellationToken));
    }
}