using Domain;
using Domain.Aggregates.UserAggregate;
using Microsoft.Extensions.DependencyInjection;

namespace Test.Domain.Services.FriendShip;

public class UserDeleteFriendRequestTests
{
    public UserDeleteFriendRequestTests()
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
        ex = Assert.Throws<Exception>(() => new FriendshipService().DeleteFriendRequest(user1, user2));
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
        user1.OutcomingRequests = new List<UserId>() { user2.Id };
        user2.IncomingRequests = new List<UserId>() { user1.Id };
        new FriendshipService().DeleteFriendRequest(user1, user2);
        Assert.DoesNotContain(user2.Id, user1.OutcomingRequests);
        Assert.DoesNotContain(user1.Id, user2.IncomingRequests);
    }
}