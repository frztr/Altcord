using Domain.Aggregates.User;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

namespace DomainTests.Services.FriendshipService;

public class FriendshipServiceTests(ITestOutputHelper testOutputHelper, TestFixture fixture)
    : TestBedWithDI<TestFixture>(testOutputHelper,
        fixture)
{
    [Inject] private Domain.Services.Friendship.FriendshipService FriendshipService { get; set; } = null!;

    [Fact]
    public void FriendshipServiceAcceptRequestSuccess()
    {
        var user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "user",
            "avatar",
            incomingRequests: [user2Id]
        ).Value;
        User user2 = User.Create(
            user2Id,
            "user",
            "avatar",
            outcomingRequests: [user1.Id]
        ).Value;
        FriendshipService.AcceptRequest(user2, user1);
        Assert.Contains(user2.Id, user1.Friends);
        Assert.Contains(user1.Id, user2.Friends);
        Assert.DoesNotContain(user2.Id, user1.IncomingRequests);
        Assert.DoesNotContain(user1.Id, user2.OutcomingRequests);
    }

    [Fact]
    public void FriendshipServiceCancelRequestSuccess()
    {
        var user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "user",
            "avatar",
            outcomingRequests: [user2Id]
        ).Value;
        User user2 = User.Create(
            user2Id,
            "user",
            "avatar",
            incomingRequests: [user1.Id]
        ).Value;
        FriendshipService.CancelOutgoingFriendRequest(user1, user2);
        Assert.DoesNotContain(user2.Id, user1.OutcomingRequests);
        Assert.DoesNotContain(user1.Id, user2.IncomingRequests);
    }

    [Fact]
    public void FriendshipServiceDeclineRequestSuccess()
    {
        var user2Id = new UserId(Guid.NewGuid());
        User user1 = User.Create(
            new UserId(Guid.NewGuid()),
            "user",
            "avatar",
            outcomingRequests: [user2Id]
        ).Value;
        User user2 = User.Create(
            user2Id,
            "user",
            "avatar",
            incomingRequests: [user1.Id]
        ).Value;
        FriendshipService.DeclineIncomingFriendRequest(user1, user2);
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
            friends: [user2Id]
        ).Value;
        User user2 = User.Create(
            user2Id,
            "user",
            "avatar",
            friends: [user1.Id]
        ).Value;
        FriendshipService.RemoveFriend(user1, user2);
        Assert.DoesNotContain(user2.Id, user1.Friends);
        Assert.DoesNotContain(user1.Id, user2.Friends);
    }
}