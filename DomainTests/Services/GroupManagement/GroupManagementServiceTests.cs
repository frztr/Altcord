using Domain;
using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.Group;
using Domain.Aggregates.User;
using Domain.Events;
using Domain.Events.Chat;
using Domain.Events.Group;
using Domain.Services.GroupManagement;
using Domain.Services.RoomCalling;
using Domain.Utils;
using Moq;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

namespace DomainTests.Services.GroupManagement;

public sealed class GroupManagementServiceTests(ITestOutputHelper testOutputHelper, TestFixture fixture)
    : TestBedWithDI<TestFixture>(testOutputHelper, fixture)
{
    [Inject] private GroupManagementService GroupManagementService { get; set; } = null!;
    
    [Inject] private Mock<IDomainEventSink> DomainEventSink { get; set; } = null!;
    
    [Inject] private RoomCallingService RoomCallingService { get; set; } = null!;
    
    [Fact]
    public void LeaveEnqueuesGroupMemberLeftWhenOthersRemain()
    {
        DomainEventSink.Invocations.Clear();
        UserId a = new(Guid.NewGuid());
        UserId b = new(Guid.NewGuid());
        Group group = Group.Create(new GroupId(Guid.NewGuid()), [a, b], null).Value;
        User actor = User.Create(a, "a").Value;
        Result<LeaveGroupResult> r = GroupManagementService.Leave(
            new GroupLeaveContext(group, actor, activeCallDisconnectionContext: null));
        Assert.True(r.IsSuccess);
        Assert.False(r.Value.ShouldDeleteGroup);
        DomainEventSink.Verify(s => s.Enqueue(It.IsAny<GroupMemberLeftEvent>()), Times.Once);
        DomainEventSink.Verify(s => s.Enqueue(It.IsAny<ChatDestroyEvent>()), Times.Never);
    }
    
    [Fact]
    public void LeaveEnqueuesChatDestroyWhenGroupBecomesEmpty()
    {
        DomainEventSink.Invocations.Clear();
        UserId actorId = new(Guid.NewGuid());
        Group group = Group.Rehydrate(new GroupId(Guid.NewGuid()), [actorId], null).Value;
        User actor = User.Create(actorId, "a").Value;
        Result<LeaveGroupResult> r = GroupManagementService.Leave(new GroupLeaveContext(group, actor, null));
        Assert.True(r.IsSuccess);
        Assert.True(r.Value.ShouldDeleteGroup);
        DomainEventSink.Verify(s => s.Enqueue(It.IsAny<GroupMemberLeftEvent>()), Times.Once);
        DomainEventSink.Verify(s => s.Enqueue(It.IsAny<ChatDestroyEvent>()), Times.Once);
    }
    
    [Fact]
    public void LeaveReturnsFailureWhenActorNotInGroup()
    {
        DomainEventSink.Invocations.Clear();
        UserId a = new(Guid.NewGuid());
        UserId b = new(Guid.NewGuid());
        Group group = Group.Create(new GroupId(Guid.NewGuid()), [a, b], null).Value;
        User stranger = User.Create(new UserId(Guid.NewGuid()), "x").Value;
        Result<LeaveGroupResult> r = GroupManagementService.Leave(new GroupLeaveContext(group, stranger, null));
        Assert.True(r.IsFailure);
        Assert.Equal("Пользователь не находится в данной группе.", r.Error);
        DomainEventSink.Verify(s => s.Enqueue(It.IsAny<IDomainEvent>()), Times.Never);
    }
    
    [Fact]
    public void LeaveWithActiveCallDisconnectsAndEndsCallWhenTwoClientsRemain()
    {
        DomainEventSink.Invocations.Clear();
        User userA = User.Create(new UserId(Guid.NewGuid()), "a").Value;
        User userB = User.Create(new UserId(Guid.NewGuid()), "b").Value;
        Client clientA = Client.Create(new ClientId(Guid.NewGuid()), userA.Id, null).Value;
        Client clientB = Client.Create(new ClientId(Guid.NewGuid()), userB.Id, null).Value;
        Group group = Group.Create(new GroupId(Guid.NewGuid()), [userA.Id, userB.Id], null).Value;
        RoomConnectionContext joinA = new(group, null, clientA);
        Assert.True(RoomCallingService.JoinCall(joinA).IsSuccess);
        Call activeCall = joinA.ActiveCall!;
        RoomConnectionContext joinB = new(group, activeCall, clientB);
        Assert.True(RoomCallingService.JoinCall(joinB).IsSuccess);
        RoomDisconnectionContext disconnectionContext = new(group, activeCall, clientA, clientB);
        Result<LeaveGroupResult> result =
            GroupManagementService.Leave(new GroupLeaveContext(group, userA, disconnectionContext));
        Assert.True(result.IsSuccess);
        Assert.False(result.Value.ShouldDeleteGroup);
        Assert.DoesNotContain(userA.Id, group.Users);
        Assert.Equal(CallStatus.ENDED, activeCall.CallStatus);
        Assert.Null(group.ActiveCallId);
        DomainEventSink.Verify(x => x.Enqueue(It.IsAny<GroupMemberLeftEvent>()), Times.Once);
        DomainEventSink.Verify(x => x.Enqueue(It.IsAny<ChatDestroyEvent>()), Times.Never);
    }
    
    [Fact]
    public void AddUserEnqueuesGroupMemberAddedWhenActorIsMember()
    {
        DomainEventSink.Invocations.Clear();
        UserId actorId = new(Guid.NewGuid());
        UserId memberId = new(Guid.NewGuid());
        UserId addedUserId = new(Guid.NewGuid());
        Group group = Group.Create(new GroupId(Guid.NewGuid()), [actorId, memberId], null).Value;
        User actor = User.Create(actorId, "actor").Value;
        User addedUser = User.Create(addedUserId, "added").Value;
        Result result = GroupManagementService.AddUser(
            new GroupAddUserContext(group, actor, addedUser));
        Assert.True(result.IsSuccess);
        Assert.Contains(addedUserId, group.Users);
        DomainEventSink.Verify(s => s.Enqueue(It.Is<GroupMemberAddedEvent>(e =>
            e.GroupId.Equals(group.Id) &&
            e.AddedByUserId.Equals(actorId) &&
            e.AddedUserId.Equals(addedUserId))), Times.Once);
    }
}
