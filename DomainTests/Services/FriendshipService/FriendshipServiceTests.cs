using Domain;
using Domain.Aggregates.User;
using Domain.Services.Friendship;
using DomainTests;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

public class FriendshipServiceTests : TestBedWithDI<TestFixture>
{
    [Inject] public FriendshipService FriendshipService { get; set; } = null!;

    public FriendshipServiceTests(ITestOutputHelper testOutputHelper, TestFixture fixture) : base(testOutputHelper,
        fixture)
    {
        DomainEventPublisher.Init(
            new ServiceCollection().BuildServiceProvider()
        );
    }

    [Fact]
    public void FriendshipServiceAcceptRequestSuccess()
    {
        var user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "user",
            "avatar",
            incomingRequests: new List<UserId>() { user2Id }
        ).Value;
        User user2 = User.Create(
            user2Id,
            "user",
            "avatar",
            outcomingRequests: new List<UserId>() { user1.Id }
        ).Value;
        FriendshipService.AcceptRequest(user2, user1);
        Assert.Contains(user2.Id, user1.Friends);
        Assert.Contains(user1.Id, user2.Friends);
        Assert.DoesNotContain(user2.Id, user1.IncomingRequests);
        Assert.DoesNotContain(user1.Id, user2.OutcomingRequests);
    }

    [Fact]
    public void FriendshipServiceDeleteRequestSuccess()
    {
        var user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "user",
            "avatar",
            outcomingRequests: new List<UserId>() { user2Id }
        ).Value;
        User user2 = User.Create(
            user2Id,
            "user",
            "avatar",
            incomingRequests: new List<UserId>() { user1.Id }
        ).Value;
        FriendshipService.DeclineRequest(user1, user2);
        Assert.DoesNotContain(user2.Id, user1.OutcomingRequests);
        Assert.DoesNotContain(user1.Id, user2.IncomingRequests);
    }

    [Fact]
    public void FriendshipServiceSendRequestSuccess()
    {
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "user",
            "avatar"
        ).Value;
        User user2 = User.Create(
            new UserId(Guid.NewGuid()),
            "user",
            "avatar"
        ).Value;
        FriendshipService.SendFriendRequest(user1, user2);
        Assert.Contains(user2.Id, user1.OutcomingRequests);
        Assert.Contains(user1.Id, user2.IncomingRequests);
    }

    [Fact]
    public void FriendshipServiceRemoveFriendSuccess()
    {
        var user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "user",
            "avatar",
            friends: new List<UserId>() { user2Id }
        ).Value;
        User user2 = User.Create(
            user2Id,
            "user",
            "avatar",
            friends: new List<UserId>() { user1.Id }
        ).Value;
        FriendshipService.RemoveFriend(user1, user2);
        Assert.DoesNotContain(user2.Id, user1.Friends);
        Assert.DoesNotContain(user1.Id, user2.Friends);
    }
}