using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Infrastructure.Persistence.Entities;
using Infrastructure.Persistence.Mapping;

namespace InfrastructureTests.Tests.Mapping;

public sealed class UserMapperTests
{
    private readonly UserMapper _mapper = new();

    [Fact]
    public void ToEntityCombinesIncomingAndOutgoingRequests()
    {
        UserId userId = new UserId(Guid.NewGuid());
        User domain = User.Create(userId, "alice").Value;
        List<UserFriendEntity> friends =
            [new() { UserId = userId, FriendUserId = new UserId(Guid.NewGuid()) }];
        List<UserFriendRequestEntity> incoming =
        [
            new()
            {
                UserId = userId,
                OtherUserId = new UserId(Guid.NewGuid()),
                Direction = FriendRequestDirectionEntity.Incoming
            }
        ];
        List<UserFriendRequestEntity> outgoing =
        [
            new()
            {
                UserId = userId,
                OtherUserId = new UserId(Guid.NewGuid()),
                Direction = FriendRequestDirectionEntity.Outgoing
            }
        ];
        List<UserServerMembershipEntity> memberships =
        [
            new()
            {
                UserId = userId,
                ServerId = new ServerId(Guid.NewGuid())
            }
        ];
        UserEntity entity = _mapper.ToEntity(domain, friends, incoming, outgoing, memberships);
        Assert.Single(entity.Friends);
        Assert.Equal(2, entity.FriendRequests.Count);
        Assert.Single(entity.Servers);
    }

    [Fact]
    public void ToDomainMapsAllLists()
    {
        UserId userId = new UserId(Guid.NewGuid());
        UserId friendId = new UserId(Guid.NewGuid());
        UserId incomingId = new UserId(Guid.NewGuid());
        UserId outgoingId = new UserId(Guid.NewGuid());
        ServerId serverId = new ServerId(Guid.NewGuid());
        UserEntity entity = new UserEntity
        {
            Id = userId,
            Name = "user",
            Avatar = "avatar"
        };
        List<UserFriendEntity> friends = [new() { UserId = userId, FriendUserId = friendId }];
        List<UserFriendRequestEntity> incoming =
        [
            new() { UserId = userId, OtherUserId = incomingId, Direction = FriendRequestDirectionEntity.Incoming }
        ];
        List<UserFriendRequestEntity> outgoing =
        [
            new() { UserId = userId, OtherUserId = outgoingId, Direction = FriendRequestDirectionEntity.Outgoing }
        ];
        List<UserServerMembershipEntity> memberships =
            [new() { UserId = userId, ServerId = serverId }];
        User domain = _mapper.ToDomain(entity, friends, incoming, outgoing, memberships);
        Assert.Contains(friendId, domain.Friends);
        Assert.Contains(incomingId, domain.IncomingRequests);
        Assert.Contains(outgoingId, domain.OutcomingRequests);
        Assert.Contains(serverId, domain.Servers);
    }

    [Fact]
    public void ApplyToTrackedUpdatesCollections()
    {
        User domain = User.Create(
            new UserId(Guid.NewGuid()),
            "bob",
            "avatar",
            [new UserId(Guid.NewGuid())],
            [new UserId(Guid.NewGuid())],
            [new UserId(Guid.NewGuid())],
            [new ServerId(Guid.NewGuid())]
        ).Value;
        UserEntity tracked = new UserEntity
        {
            Id = domain.Id,
            Name = "old",
            Avatar = "old"
        };
        _mapper.ApplyToTracked(domain, tracked);
        Assert.Equal("bob", tracked.Name);
        Assert.Equal("avatar", tracked.Avatar);
        Assert.Single(tracked.Friends);
        Assert.Equal(2, tracked.FriendRequests.Count);
        Assert.Single(tracked.Servers);
    }
}