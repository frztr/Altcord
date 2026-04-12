using ApplicationLayer.Auth;
using ApplicationLayer.Friends.DeclineFriendRequest;
using ApplicationLayer.Socket.Abstractions;
using ApplicationLayer.Socket.Friends.Request.Accepted;
using ApplicationTests.Socket;
using Domain.Aggregates.Client;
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
    private ISocketSessionService SocketSessionService => GetService<ISocketSessionService>();
    private CapturingSocketPushGateway SocketPushGateway => GetService<CapturingSocketPushGateway>();
    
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
    
    [Fact]
    public async Task MediatorDeclinePushesFriendsRequestDeclinedToSenderConnectionsOnly()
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
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        SocketSessionService.Bind("conn-from", new ClientId(Guid.NewGuid()), fromId);
        SocketSessionService.Bind("conn-to", new ClientId(Guid.NewGuid()), toId);
        Result result = await Mediator.Send(
            new DeclineFriendRequestCommand(fromId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Single(SocketPushGateway.Calls);
        var call = SocketPushGateway.Calls[0];
        Assert.Equal("friends.request.declined", call.Method);
        Assert.Contains("conn-from", call.ConnectionIds);
        Assert.DoesNotContain("conn-to", call.ConnectionIds);
        FriendRequestStatusChangedSocketDto dto = Assert.IsType<FriendRequestStatusChangedSocketDto>(call.Payload);
        Assert.Equal(toId.Value, dto.UserId);
    }
}