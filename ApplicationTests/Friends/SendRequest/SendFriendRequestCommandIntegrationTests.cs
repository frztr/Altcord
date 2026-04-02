using ApplicationLayer.Auth;
using ApplicationLayer.Friends.SendRequest;
using Domain;
using Domain.Aggregates.User;
using Domain.Errors;
using Domain.Repositories;
using Domain.Utils;
using Infrastructure.Persistence.Entities;
using Microsoft.Extensions.DependencyInjection;
using Testing.Fixtures;

namespace ApplicationTests.Friends.SendRequest;

public sealed class SendFriendRequestCommandIntegrationTests(PostgresFixture postgresFixture)
    : ApplicationIntegrationTestBase(postgresFixture)
{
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
}