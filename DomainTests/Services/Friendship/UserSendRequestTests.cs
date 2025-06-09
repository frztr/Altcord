using Domain;
using Domain.Aggregates.UserAggregate;
using Microsoft.Extensions.DependencyInjection;

namespace Test.Domain.Services.FriendShip;

public class UserSendRequestTests
{
    public UserSendRequestTests()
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
        ex = Assert.Throws<Exception>(() => new FriendshipService().SendFriendRequest(user1, user1));
        Assert.Equal("Отправитель заявки и получатель не должны совпадать.", ex.Message);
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
        user1.Friends = new List<UserId>() { user2.Id };
        user2.Friends = new List<UserId>() { user1.Id };
        Exception ex;
        ex = Assert.Throws<Exception>(() => new FriendshipService().SendFriendRequest(user1, user2));
        Assert.Equal("Пользователи уже друзья.", ex.Message);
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
        user1.OutcomingRequests = new List<UserId>() { user2.Id };
        Exception ex;
        ex = Assert.Throws<Exception>(() => new FriendshipService().SendFriendRequest(user1, user2));
        Assert.Equal("Заявка данному пользователю уже отправлена.", ex.Message);
    }
    [Fact]
    public void Test4()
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
        Exception ex;
        ex = Assert.Throws<Exception>(() => new FriendshipService().SendFriendRequest(user1, user2));
        Assert.Equal("Заявка от данного пользователя к текущему существует.", ex.Message);
    }

    [Fact]
    public void Test5()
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
        user2.IncomingRequests = Enumerable.Repeat(new UserId(Guid.NewGuid()), 500).ToList();
        Exception ex;
        ex = Assert.Throws<Exception>(() => new FriendshipService().SendFriendRequest(user1, user2));
        Assert.Equal("Пользователь не может получать заявки.", ex.Message);
    }

    [Fact]
    public void Test6()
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
        user1.OutcomingRequests = Enumerable.Repeat(new UserId(Guid.NewGuid()), 500).ToList();
        Exception ex;
        ex = Assert.Throws<Exception>(() => new FriendshipService().SendFriendRequest(user1, user2));
        Assert.Equal("Данный пользователь не может отправлять заявки.", ex.Message);
    }

    [Fact]
    public void Test7()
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
        new FriendshipService().SendFriendRequest(user1, user2);
        Assert.Contains(user2.Id, user1.OutcomingRequests);
        Assert.Contains(user1.Id, user2.IncomingRequests);
    }
}