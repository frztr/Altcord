using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Socket.Group;
using Domain.Aggregates.Client;
using Domain.Aggregates.Group;
using Domain.Aggregates.User;
using Domain.Events.Group;
using Domain.Repositories;
using Infrastructure.Persistence.Entities;
using Infrastructure.Socket.Group;
using Testing.Fixtures;

namespace ApplicationTests.Socket.Group;

public sealed class GroupCreatedEventSubscriberTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private ISocketSessionService SocketSession => GetService<ISocketSessionService>();
    private CapturingSocketPushGateway Gateway => GetService<CapturingSocketPushGateway>();
    private IUserRepository UserRepository => GetService<IUserRepository>();
    
    [Fact]
    public async Task SubscriberPushesGroupCreatedToMembersExceptCreator()
    {
        UserId creator = new(Guid.NewGuid());
        UserId memberA = new(Guid.NewGuid());
        UserId memberB = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = creator, Name = "creator", Avatar = string.Empty },
            new UserEntity { Id = memberA, Name = "a", Avatar = string.Empty },
            new UserEntity { Id = memberB, Name = "b", Avatar = string.Empty });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        SocketSession.Bind("conn-creator", new ClientId(Guid.NewGuid()), creator);
        SocketSession.Bind("conn-a", new ClientId(Guid.NewGuid()), memberA);
        SocketSession.Bind("conn-b", new ClientId(Guid.NewGuid()), memberB);
        Gateway.Calls.Clear();
        var subscriber = new GroupCreatedEventSubscriber(SocketSession, Gateway, UserRepository);
        await subscriber.Handle(new GroupCreatedEvent(
            new GroupId(Guid.NewGuid()),
            creator,
            [creator, memberA, memberB]));
        var call = Assert.Single(Gateway.Calls);
        Assert.Equal("group.created", call.Method);
        Assert.DoesNotContain("conn-creator", call.ConnectionIds);
        Assert.Contains("conn-a", call.ConnectionIds);
        Assert.Contains("conn-b", call.ConnectionIds);
        GroupCreatedSocketDto payload = Assert.IsType<GroupCreatedSocketDto>(call.Payload);
        Assert.Equal(3, payload.Members.Count);
        Assert.Contains(payload.Members, x => x.Id == creator.Value && x.Name == "creator");
        Assert.Contains(payload.Members, x => x.Id == memberA.Value && x.Name == "a");
        Assert.Contains(payload.Members, x => x.Id == memberB.Value && x.Name == "b");
    }
    
    [Fact]
    public async Task SubscriberDoesNothingWhenNoRecipientConnections()
    {
        UserId creator = new(Guid.NewGuid());
        UserId memberA = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = creator, Name = "creator", Avatar = string.Empty },
            new UserEntity { Id = memberA, Name = "a", Avatar = string.Empty });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        SocketSession.Bind("conn-creator", new ClientId(Guid.NewGuid()), creator);
        Gateway.Calls.Clear();
        var subscriber = new GroupCreatedEventSubscriber(SocketSession, Gateway, UserRepository);
        await subscriber.Handle(new GroupCreatedEvent(
            new GroupId(Guid.NewGuid()),
            creator,
            [creator, memberA]));
        Assert.Empty(Gateway.Calls);
    }
}