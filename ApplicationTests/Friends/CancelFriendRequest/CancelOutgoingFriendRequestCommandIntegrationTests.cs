using ApplicationLayer.Auth;
using ApplicationLayer.Friends.CancelFriendRequest;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.Friends.CancelFriendRequest;

public sealed class CancelOutgoingFriendRequestCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    [Fact]
    public async Task MediatorCancelClearsOutgoingAndIncomingRequest()
    {
        UserId fromId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId toId = new(Guid.NewGuid());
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
            new CancelFriendRequestCommand(toId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        IUserRepository repo = GetService<IUserRepository>();
        User? from = repo.FindById(fromId);
        User? to = repo.FindById(toId);
        Assert.NotNull(from);
        Assert.NotNull(to);
        Assert.DoesNotContain(toId, from!.OutcomingRequests);
        Assert.DoesNotContain(fromId, to!.IncomingRequests);
    }
    
    [Fact]
    public async Task MediatorCancelReturnsFailureWhenNoOutgoingRequest()
    {
        UserId fromId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId toId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = fromId, Name = "a", Avatar = string.Empty },
            new UserEntity { Id = toId, Name = "b", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new CancelFriendRequestCommand(toId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
    }
    
    [Fact]
    public async Task MediatorCancelThrowsWhenRecipientMissing()
    {
        UserId fromId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId toId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = fromId, Name = "solo", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(new CancelFriendRequestCommand(toId.Value), TestContext.Current.CancellationToken));
    }
}