using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Socket.Group;
using Domain.Aggregates.Client;
using Domain.Aggregates.Group;
using Domain.Aggregates.User;
using Domain.Events.Group;
using Domain.Repositories;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.Socket.Group;

public sealed class GroupMemberAddedEventSubscriberTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private ISocketSessionService SocketSession => GetService<ISocketSessionService>();
    private CapturingSocketPushGateway Gateway => GetService<CapturingSocketPushGateway>();
    private IRoomRepository RoomRepository => GetService<IRoomRepository>();
    
    [Fact]
    public async Task SubscriberPushesGroupMemberAddedToAllGroupMembersConnections()
    {
        Guid groupId = Guid.NewGuid();
        UserId actorId = new(Guid.NewGuid());
        UserId memberA = new(Guid.NewGuid());
        UserId addedUser = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = actorId, Name = "actor", Avatar = string.Empty },
            new UserEntity { Id = memberA, Name = "a", Avatar = string.Empty },
            new UserEntity { Id = addedUser, Name = "added", Avatar = string.Empty });
        Db.Groups.Add(new GroupEntity
        {
            Id = groupId,
            ActiveCallId = null,
            Users =
            [
                new GroupUserEntity { GroupId = groupId, UserId = actorId },
                new GroupUserEntity { GroupId = groupId, UserId = memberA },
                new GroupUserEntity { GroupId = groupId, UserId = addedUser }
            ]
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        SocketSession.Bind("conn-actor", new ClientId(Guid.NewGuid()), actorId);
        SocketSession.Bind("conn-a", new ClientId(Guid.NewGuid()), memberA);
        SocketSession.Bind("conn-added", new ClientId(Guid.NewGuid()), addedUser);
        Gateway.Calls.Clear();
        var subscriber = new GroupMemberAddedEventSubscriber(RoomRepository, SocketSession, Gateway);
        await subscriber.Handle(new GroupMemberAddedEvent(new GroupId(groupId), actorId, addedUser));
        var (connectionIds, method, payload) = Assert.Single(Gateway.Calls);
        Assert.Equal("group.member.added", method);
        Assert.Contains("conn-actor", connectionIds);
        Assert.Contains("conn-a", connectionIds);
        Assert.Contains("conn-added", connectionIds);
        GroupMemberAddedSocketDto dto = Assert.IsType<GroupMemberAddedSocketDto>(payload);
        Assert.Equal(groupId, dto.GroupId);
        Assert.Equal(actorId.Value, dto.AddedBy);
        Assert.Equal(addedUser.Value, dto.UserId);
    }
}
