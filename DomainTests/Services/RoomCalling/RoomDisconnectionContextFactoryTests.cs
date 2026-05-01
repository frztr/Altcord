using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.Group;
using Domain.Aggregates.User;
using Domain.Repositories;
using Domain.Services.RoomCalling;
using Moq;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

namespace DomainTests.Services.RoomCalling;

public sealed class RoomDisconnectionContextFactoryTests(ITestOutputHelper testOutputHelper, TestFixture fixture)
    : TestBedWithDI<TestFixture>(testOutputHelper, fixture)
{
    [Inject] private RoomCallingService RoomCallingService { get; set; } = null!;

    [Inject] private RoomDisconnectionContextFactory RoomDisconnectionContextFactory { get; set; } = null!;
    
    [Inject] private Mock<ICallRepository> CallRepository { get; set; } = null!;
    
    [Inject] private Mock<IClientRepository> ClientRepository { get; set; } = null!;
    
    [Fact]
    public void CreateFailsWhenRoomHasNoActiveCall()
    {
        User actor = User.Create(new UserId(Guid.NewGuid()), "actor").Value;
        Group group = Group.Create(new GroupId(Guid.NewGuid()), [actor.Id], null).Value;
        var result = RoomDisconnectionContextFactory.Create(group, actor);
        Assert.True(result.IsFailure);
        Assert.Equal("У группы нет активного звонка", result.Error);
    }
    
    [Fact]
    public void CreateFailsWhenActorClientNotFoundInCall()
    {
        ClientRepository.Reset();
        CallRepository.Reset();
        User actor = User.Create(new UserId(Guid.NewGuid()), "actor").Value;
        User other = User.Create(new UserId(Guid.NewGuid()), "other").Value;
        Client otherClient = Client.Create(new ClientId(Guid.NewGuid()), other.Id, null).Value;
        Group group = Group.Create(new GroupId(Guid.NewGuid()), [actor.Id, other.Id], null).Value;
        Assert.True(RoomCallingService.JoinCall(new RoomConnectionContext(group, null, otherClient)).IsSuccess);
        CallId activeCallId = group.ActiveCallId!;
        CallRepository.Setup(r => r.GetById(activeCallId)).Returns(
            Call.Create(activeCallId, CallStatus.ACTIVE, group.Id, DateTime.UtcNow, null, [otherClient]).Value);
        var result = RoomDisconnectionContextFactory.Create(group, actor);
        Assert.True(result.IsFailure);
        Assert.Equal("Не найден клиент данного пользователя в текущем звонке комнаты", result.Error);
        ClientRepository.Verify(r => r.GetById(It.IsAny<ClientId>()), Times.Never);
    }
    
    [Fact]
    public void CreateReturnsContextWithLastClientWhenExactlyTwoClientsRemain()
    {
        User actor = User.Create(new UserId(Guid.NewGuid()), "actor").Value;
        User member = User.Create(new UserId(Guid.NewGuid()), "member").Value;
        Client actorClient = Client.Create(new ClientId(Guid.NewGuid()), actor.Id, null).Value;
        Client memberClient = Client.Create(new ClientId(Guid.NewGuid()), member.Id, null).Value;
        Group group = Group.Create(new GroupId(Guid.NewGuid()), [actor.Id, member.Id], null).Value;
        RoomConnectionContext joinActor = new(group, null, actorClient);
        Assert.True(RoomCallingService.JoinCall(joinActor).IsSuccess);
        Call activeCall = joinActor.ActiveCall!;
        Assert.True(RoomCallingService.JoinCall(new RoomConnectionContext(group, activeCall, memberClient)).IsSuccess);
        CallRepository.Setup(r => r.GetById(activeCall.Id)).Returns(activeCall);
        ClientRepository.Setup(r => r.GetById(actorClient.Id)).Returns(actorClient);
        ClientRepository.Setup(r => r.GetById(memberClient.Id)).Returns(memberClient);
        var result = RoomDisconnectionContextFactory.Create(group, actor);
        Assert.True(result.IsSuccess);
        Assert.Equal(group, result.Value.Room);
        Assert.Equal(activeCall, result.Value.ActiveCall);
        Assert.Equal(actorClient.Id, result.Value.Client.Id);
        Assert.NotNull(result.Value.LastClient);
        Assert.Equal(memberClient.Id, result.Value.LastClient!.Id);
    }
    
    [Fact]
    public void CreateReturnsContextWithoutLastClientWhenMoreThanTwoClientsInCall()
    {
        User actor = User.Create(new UserId(Guid.NewGuid()), "actor").Value;
        User memberA = User.Create(new UserId(Guid.NewGuid()), "memberA").Value;
        User memberB = User.Create(new UserId(Guid.NewGuid()), "memberB").Value;
        Client actorClient = Client.Create(new ClientId(Guid.NewGuid()), actor.Id, null).Value;
        Client memberAClient = Client.Create(new ClientId(Guid.NewGuid()), memberA.Id, null).Value;
        Client memberBClient = Client.Create(new ClientId(Guid.NewGuid()), memberB.Id, null).Value;
        Group group = Group.Create(new GroupId(Guid.NewGuid()), [actor.Id, memberA.Id, memberB.Id], null).Value;
        RoomConnectionContext joinActor = new(group, null, actorClient);
        Assert.True(RoomCallingService.JoinCall(joinActor).IsSuccess);
        Call activeCall = joinActor.ActiveCall!;
        Assert.True(RoomCallingService.JoinCall(new RoomConnectionContext(group, activeCall, memberAClient)).IsSuccess);
        Assert.True(RoomCallingService.JoinCall(new RoomConnectionContext(group, activeCall, memberBClient)).IsSuccess);
        CallRepository.Setup(r => r.GetById(activeCall.Id)).Returns(activeCall);
        ClientRepository.Setup(r => r.GetById(actorClient.Id)).Returns(actorClient);
        var result = RoomDisconnectionContextFactory.Create(group, actor);
        Assert.True(result.IsSuccess);
        Assert.Equal(actorClient.Id, result.Value.Client.Id);
        Assert.Null(result.Value.LastClient);
    }
}

