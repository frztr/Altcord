using Domain;
using Domain.Aggregates.Group;
using Domain.Aggregates.User;
using Domain.Events;
using Domain.Events.Chat;
using Domain.Events.Group;
using Domain.Services.GroupManagement;
using Domain.Services.RoomCalling;
using Domain.Services.VoiceChatConnection;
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
    [Inject] private VoiceChatConnectionService VoiceChatConnectionService { get; set; } = null!;
    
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
}
