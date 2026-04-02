using ApplicationLayer.Auth;
using ApplicationLayer.Friends.SendRequest;
using Domain;
using Domain.Aggregates.User;
using Domain.Repositories;
using Domain.Services.Friendship;
using Domain.Utils;
using Moq;

namespace ApplicationTests.Friends.SendRequest;

public sealed class SendFriendRequestCommandHandlerTests
{
    IDomainEventSink domainEventSink = new Mock<IDomainEventSink>().Object;

    [Fact]
    public async Task HandleSavesBothUsersWhenServiceSucceeds()
    {
        UserId fromId = new(Guid.NewGuid());
        UserId toId = new(Guid.NewGuid());
        User fromUser = User.Create(fromId, "a").Value;
        User toUser = User.Create(toId, "b").Value;
        StubUserRepository repo = new(fromUser, toUser);
        FakeFriendshipService friendship = new(Result.Success(), domainEventSink);
        SendFriendRequestCommandHandler handler = new(
            new FixedCurrentUser(fromId),
            repo,
            friendship);
        Result result = await handler.Handle(
            new SendFriendRequestCommand(toId.Value),
            CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Equal(2, repo.SaveCount);
    }

    private sealed class FixedCurrentUser(UserId id) : ICurrentUser
    {
        public bool IsAuthenticated => true;
        public UserId? UserId => id;
        public UserId GetRequiredUserId() => id;
    }

    private sealed class StubUserRepository(User from, User to) : IUserRepository
    {
        public int SaveCount { get; private set; }
        public UserId GetNextId() => throw new NotImplementedException();
        public User GetById(UserId id) => throw new NotImplementedException();
        public User? FindById(UserId id) => id.Equals(from.Id) ? from : id.Equals(to.Id) ? to : null;
        public IEnumerable<User> GetAllById(IEnumerable<UserId> ids) => throw new NotImplementedException();
        public void Add(User aggregate) => throw new NotImplementedException();
        public void Delete(User aggregate) => throw new NotImplementedException();
        public void Save(User aggregate) => SaveCount++;
    }

    private sealed class FakeFriendshipService(Result outcome, IDomainEventSink domainEventSink) : FriendshipService(
        domainEventSink)
    {
    }
}