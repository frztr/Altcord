using Domain;
using Domain.Aggregates.UserAggregate;
using Microsoft.Extensions.DependencyInjection;

namespace Test.Domain.Services.FriendShip;

public class UserAddFriendTests
{
    public UserAddFriendTests()
    {
        DomainEventPublisher.Init(new ServiceCollection().BuildServiceProvider());
    }

    [Fact]
    public void Test1()
    {
        User user1 = new User(
            new UserId(Guid.NewGuid()),
            "user",
            "avatar"
        );
        User user2 = new User(
            new UserId(Guid.NewGuid()),
            "user",
            "avatar"
        );
        Exception ex;
        ex = Assert.Throws<Exception>(() => new FriendshipService().AddFriend(user1, user2));
        Assert.Equal("Заявка от данного пользователя не найдена.", ex.Message);
    }

    [Fact]
    public void Test2()
    {
        User user1 = new User(
            new UserId(Guid.NewGuid()),
            "user",
            "avatar"
        );
        User user2 = new User(
            new UserId(Guid.NewGuid()),
            "user",
            "avatar"
        );
        user1.IncomingRequests = new List<UserId>() { user2.Id };
        user1.Friends = Enumerable.Repeat(new UserId(Guid.NewGuid()), 1000).ToList();
        Exception ex;
        ex = Assert.Throws<Exception>(() => new FriendshipService().AddFriend(user2, user1));
        Assert.Equal("Друзей не может быть более 1000.", ex.Message);
    }

    [Fact]
    public void Test3()
    {
        User user1 = new User(
            new UserId(Guid.NewGuid()),
            "user",
            "avatar"
        );
        User user2 = new User(
            new UserId(Guid.NewGuid()),
            "user",
            "avatar"
        );
        user1.IncomingRequests = new List<UserId>() { user2.Id };
        user2.OutcomingRequests = new List<UserId>() { user1.Id };
        new FriendshipService().AddFriend(user2, user1);
        Assert.Contains(user2.Id, user1.Friends);
        Assert.Contains(user1.Id, user2.Friends);
        Assert.DoesNotContain(user2.Id, user1.IncomingRequests);
        Assert.DoesNotContain(user1.Id, user2.OutcomingRequests);
    }
}