using ApplicationLayer.Auth;
using ApplicationLayer.Friends.DeclineFriendRequest;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.Friends.DeclineFriendRequest;

public sealed class DeclineFriendRequestCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    [Fact]
    public async Task MediatorDeclineClearsOutgoingAndIncomingRequest()
    {
        UserId fromId = new(Guid.NewGuid());
        UserId toId = GetService<ICurrentUser>().GetRequiredUserId();
        UserEntity sender = new()
        {
            Id = fromId,
            Name = "sender",
            Avatar = string.Empty,
            FriendRequests =
            [
                new UserFriendRequestEntity
                {
                    UserId = fromId,
                    OtherUserId = toId,
                    Direction = FriendRequestDirectionEntity.Outgoing
                }
            ]
        };
        UserEntity receiver = new()
        {
            Id = toId,
            Name = "receiver",
            Avatar = string.Empty,
            FriendRequests =
            [
                new UserFriendRequestEntity
                {
                    UserId = toId,
                    OtherUserId = fromId,
                    Direction = FriendRequestDirectionEntity.Incoming
                }
            ]
        };
        Db.Users.AddRange(sender, receiver);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new DeclineFriendRequestCommand(fromId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        IUserRepository repo = GetService<IUserRepository>();
        User? from = repo.FindById(fromId);
        User? to = repo.FindById(toId);
        Assert.NotNull(from);
        Assert.NotNull(to);
        Assert.DoesNotContain(toId, from!.OutcomingRequests);
        Assert.DoesNotContain(fromId, to!.IncomingRequests);
        Assert.DoesNotContain(toId, from.Friends);
        Assert.DoesNotContain(fromId, to.Friends);
    }
    
    [Fact]
    public async Task MediatorDeclineReturnsFailureWhenNoPendingRequest()
    {
        UserId fromId = new(Guid.NewGuid());
        UserId toId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.AddRange(
            new UserEntity { Id = fromId, Name = "a", Avatar = string.Empty },
            new UserEntity { Id = toId, Name = "b", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new DeclineFriendRequestCommand(fromId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
    }
    
    [Fact]
    public async Task MediatorDeclineThrowsWhenSenderMissing()
    {
        UserId fromId = new(Guid.NewGuid());
        UserId toId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = toId, Name = "solo", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(new DeclineFriendRequestCommand(fromId.Value), TestContext.Current.CancellationToken));
    }
}