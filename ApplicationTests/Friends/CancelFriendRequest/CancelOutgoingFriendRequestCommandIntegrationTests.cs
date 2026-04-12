using ApplicationLayer.Auth;
using ApplicationLayer.Friends.CancelFriendRequest;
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

namespace ApplicationTests.Friends.CancelFriendRequest;

public sealed class CancelOutgoingFriendRequestCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private ISocketSessionService SocketSessionService => GetService<ISocketSessionService>();
    private CapturingSocketPushGateway SocketPushGateway => GetService<CapturingSocketPushGateway>();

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

    [Fact]
    public async Task MediatorCancelPushesFriendsRequestCancelledToRecipientConnectionsOnly()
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
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        SocketSessionService.Bind("conn-from", new ClientId(Guid.NewGuid()), fromId);
        SocketSessionService.Bind("conn-to", new ClientId(Guid.NewGuid()), toId);
        Result result = await Mediator.Send(
            new CancelFriendRequestCommand(toId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Single(SocketPushGateway.Calls);
        var call = SocketPushGateway.Calls[0];
        Assert.Equal("friends.request.cancelled", call.Method);
        Assert.Contains("conn-to", call.ConnectionIds);
        Assert.DoesNotContain("conn-from", call.ConnectionIds);
        FriendRequestStatusChangedSocketDto dto = Assert.IsType<FriendRequestStatusChangedSocketDto>(call.Payload);
        Assert.Equal(fromId.Value, dto.UserId);
    }
}