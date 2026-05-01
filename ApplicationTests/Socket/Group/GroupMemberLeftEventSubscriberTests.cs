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

public sealed class GroupMemberLeftEventSubscriberTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private ISocketSessionService SocketSession => GetService<ISocketSessionService>();
    private CapturingSocketPushGateway Gateway => GetService<CapturingSocketPushGateway>();
    private IRoomRepository RoomRepository => GetService<IRoomRepository>();
    
    [Fact]
    public async Task SubscriberPushesGroupMemberLeaveToRemainingMembersConnections()
    {
        Guid groupId = Guid.NewGuid();
        UserId leftUserId = new(Guid.NewGuid());
        UserId memberA = new(Guid.NewGuid());
        UserId memberB = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = leftUserId, Name = "left", Avatar = string.Empty },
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
        SocketSession.Bind("conn-a", new ClientId(Guid.NewGuid()), memberA);
        SocketSession.Bind("conn-b", new ClientId(Guid.NewGuid()), memberB);
        Gateway.Calls.Clear();
        var subscriber = new GroupMemberLeftEventSubscriber(RoomRepository, SocketSession, Gateway);
        await subscriber.Handle(new GroupMemberLeftEvent(new GroupId(groupId), leftUserId));
        var (connectionIds, method, payload) = Assert.Single(Gateway.Calls);
        Assert.Equal("group.member.leave", method);
        Assert.Contains("conn-a", connectionIds);
        Assert.Contains("conn-b", connectionIds);
        GroupMemberLeaveSocketDto dto = Assert.IsType<GroupMemberLeaveSocketDto>(payload);
        Assert.Equal(groupId, dto.GroupId);
        Assert.Equal(leftUserId.Value, dto.UserId);
    }
    
    [Fact]
    public async Task SubscriberDoesNothingWhenNoRecipientConnections()
    {
        Guid groupId = Guid.NewGuid();
        UserId leftUserId = new(Guid.NewGuid());
        UserId memberA = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = leftUserId, Name = "left", Avatar = string.Empty },
            new UserEntity { Id = memberA, Name = "a", Avatar = string.Empty });
        Db.Groups.Add(new GroupEntity
        {
            Id = groupId,
            ActiveCallId = null,
            Users = [new GroupUserEntity { GroupId = groupId, UserId = memberA }]
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Gateway.Calls.Clear();
        var subscriber = new GroupMemberLeftEventSubscriber(RoomRepository, SocketSession, Gateway);
        await subscriber.Handle(new GroupMemberLeftEvent(new GroupId(groupId), leftUserId));
        Assert.Empty(Gateway.Calls);
    }
    
    [Fact]
    public async Task SubscriberDoesNotThrowWhenGroupAlreadyDeleted()
    {
        Guid groupId = Guid.NewGuid();
        UserId leftUserId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity
        {
            Id = leftUserId,
            Name = "left",
            Avatar = string.Empty
        });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Gateway.Calls.Clear();
        var subscriber = new GroupMemberLeftEventSubscriber(RoomRepository, SocketSession, Gateway);
        Exception? ex = await Record.ExceptionAsync(
            () => subscriber.Handle(new GroupMemberLeftEvent(new GroupId(groupId), leftUserId)));
        Assert.Null(ex);
        Assert.Empty(Gateway.Calls);
    }
}
