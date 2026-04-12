using ApplicationLayer.Auth;
using ApplicationLayer.DTO;
using ApplicationLayer.Friends.SendRequest;
using ApplicationLayer.Socket.Abstractions;
using ApplicationTests.Socket;
using Domain.Aggregates.Client;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Testing.Fixtures;

namespace ApplicationTests.Friends.SendRequest;

public sealed class SendFriendRequestCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
    private ISocketSessionService SocketSessionService => GetService<ISocketSessionService>();
    private CapturingSocketPushGateway SocketPushGateway => GetService<CapturingSocketPushGateway>();

    [Fact]
    public async Task MediatorSendPersistsOutgoingAndIncomingRequest()
    {
        UserId fromId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId toId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = fromId, Name = "alice", Avatar = string.Empty },
            new UserEntity { Id = toId, Name = "bob", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new SendFriendRequestCommand(toId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        IUserRepository repo = GetService<IUserRepository>();
        User? from = repo.FindById(fromId);
        User? to = repo.FindById(toId);
        Assert.NotNull(from);
        Assert.NotNull(to);
        Assert.Contains(toId, from!.OutcomingRequests);
        Assert.Contains(fromId, to!.IncomingRequests);
    }

    [Fact]
    public async Task MediatorSendReturnsFailureOnSecondSendToSameUser()
    {
        UserId fromId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId toId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = fromId, Name = "alice2", Avatar = string.Empty },
            new UserEntity { Id = toId, Name = "bob2", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result first = await Mediator.Send(
            new SendFriendRequestCommand(toId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(first.IsSuccess);
        Result second = await Mediator.Send(
            new SendFriendRequestCommand(toId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(second.IsFailure);
    }

    [Fact]
    public async Task MediatorSendThrowsWhenTargetUserMissing()
    {
        UserId fromId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId toId = new(Guid.NewGuid());
        Db.Users.Add(new UserEntity { Id = fromId, Name = "solo", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            Mediator.Send(new SendFriendRequestCommand(toId.Value), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task MediatorSendReturnsFailureWhenSendingToSelf()
    {
        UserId fromId = GetService<ICurrentUser>().GetRequiredUserId();
        Db.Users.Add(new UserEntity { Id = fromId, Name = "self", Avatar = string.Empty });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new SendFriendRequestCommand(fromId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task MediatorSendPushesFriendsRequestReceivedToRecipientConnectionsOnly()
    {
        UserId fromId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId toId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = fromId, Name = "alice", Avatar = string.Empty },
            new UserEntity { Id = toId, Name = "bob", Avatar = string.Empty });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        SocketSessionService.Bind("conn-from", new ClientId(Guid.NewGuid()), fromId);
        SocketSessionService.Bind("conn-to", new ClientId(Guid.NewGuid()), toId);
        Result result = await Mediator.Send(
            new SendFriendRequestCommand(toId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Single(SocketPushGateway.Calls);
        var call = SocketPushGateway.Calls[0];
        Assert.Equal("friends.request.received", call.Method);
        Assert.Contains("conn-to", call.ConnectionIds);
        Assert.DoesNotContain("conn-from", call.ConnectionIds);
        SimpleUserDto dto = Assert.IsType<SimpleUserDto>(call.Payload);
        Assert.Equal(fromId.Value, dto.Id);
        Assert.Equal("alice", dto.Name);
    }

    [Fact]
    public async Task MediatorSendDoesNotPushWhenRecipientHasNoConnections()
    {
        UserId fromId = GetService<ICurrentUser>().GetRequiredUserId();
        UserId toId = new(Guid.NewGuid());
        Db.Users.AddRange(
            new UserEntity { Id = fromId, Name = "alice", Avatar = string.Empty },
            new UserEntity { Id = toId, Name = "bob", Avatar = string.Empty });
        await Db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Db.ChangeTracker.Clear();
        Result result = await Mediator.Send(
            new SendFriendRequestCommand(toId.Value),
            TestContext.Current.CancellationToken);
        Assert.True(result.IsSuccess);
        Assert.Empty(SocketPushGateway.Calls);
    }
}