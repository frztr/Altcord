using ApplicationLayer.Auth;
using ApplicationLayer.Friends.GetRequests;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.Friends.GetRequests;

public sealed class GetFriendRequestsQueryIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    [Fact]
    public async Task MediatorReturnsIncomingAndOutgoing()
    {
        UserId currentId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId incomingFromId = new(Guid.NewGuid());
        UserId outgoingToId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity
            {
                Id = incomingFromId,
                Name = "alice",
                Avatar = string.Empty
            },
            new UserEntity
            {
                Id = outgoingToId,
                Name = "bob",
                Avatar = string.Empty
            },
            new UserEntity
            {
                Id = currentId,
                Name = "me",
                Avatar = string.Empty,
                FriendRequests =
                [
                    new UserFriendRequestEntity
                    {
                        UserId = currentId,
                        OtherUserId = incomingFromId,
                        Direction = FriendRequestDirectionEntity.Incoming
                    },
                    new UserFriendRequestEntity
                    {
                        UserId = currentId,
                        OtherUserId = outgoingToId,
                        Direction = FriendRequestDirectionEntity.Outgoing
                    }
                ]
            });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result<FriendRequestsDto> result =
            await Mediator.Send(new GetFriendRequestsQuery(), TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Single(result.Value.Incoming);
        Assert.Single(result.Value.Outgoing);
        Assert.Equal(incomingFromId.Value, result.Value.Incoming[0].Id);
        Assert.Equal("alice", result.Value.Incoming[0].Name);
        Assert.Equal(outgoingToId.Value, result.Value.Outgoing[0].Id);
        Assert.Equal("bob", result.Value.Outgoing[0].Name);
    }
    
    [Fact]
    public async Task MediatorReturnsEmptyListsWhenNoRequests()
    {
        UserId currentId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = currentId, Name = "solo", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result<FriendRequestsDto> result =
            await Mediator.Send(new GetFriendRequestsQuery(), TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.Incoming);
        Assert.Empty(result.Value.Outgoing);
    }
    
    [Fact]
    public async Task MediatorThrowsWhenCurrentUserMissingInDatabase()
    {
        UserId currentId = GetService<ICurrentUser>().GetRequiredUserId();
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(new GetFriendRequestsQuery(), TestContext.Current.CancellationToken));
    }
}