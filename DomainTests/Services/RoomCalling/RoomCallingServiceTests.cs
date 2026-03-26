using Domain;
using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.Group;
using Domain.Aggregates.User;
using Domain.Entities.VoiceChat;
using Domain.Services.RoomCalling;
using Domain.Services.VoiceChatConnectionService;
using Domain.Utils;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

namespace DomainTests.Services.RoomCalling;

public class RoomCallingServiceTests : TestBedWithDI<TestFixture>
{
    [Inject] public RoomCallingService RoomCallingService { get; set; } = null!;
    
    public RoomCallingServiceTests(ITestOutputHelper testOutputHelper, TestFixture fixture) : base(testOutputHelper, fixture)
    {
        DomainEventPublisher.Init(
            new ServiceCollection().BuildServiceProvider()
        );
    }

    [Fact]
    public void RoomJoinCallFailureUserNotMemberOfRoom()
    {
        User user = User.Create(new UserId(Guid.NewGuid()), "username").Value;
        Client client = Client.Create(new ClientId(Guid.NewGuid()), user.Id, null).Value;
        Group group = Group.Create(new GroupId(Guid.NewGuid()), new List<UserId>() { new UserId(Guid.NewGuid()) }, null)
            .Value;

        Result callJoinResult = RoomCallingService.JoinCall(new RoomConnectionContext(group, null, client));
        Assert.True(callJoinResult.IsFailure);
        Assert.Equal("Пользователь не может быть подключен к этому звонку", callJoinResult.Error);
    }

    [Fact]
    public void RoomJoinCallSuccess()
    {
        User user = User.Create(new UserId(Guid.NewGuid()), "username").Value;
        Client client = Client.Create(new ClientId(Guid.NewGuid()), user.Id, null).Value;
        Group group = Group.Create(new GroupId(Guid.NewGuid()), new List<UserId>() { user.Id }, null)
            .Value;

        Result callJoinResult = RoomCallingService.JoinCall(new RoomConnectionContext(group, null, client));
        Assert.True(callJoinResult.IsSuccess);
    }

    [Fact]
    public void RoomDisconnectCallSuccess()
    {
        User user1 = User.Create(new UserId(Guid.NewGuid()), "username").Value;
        Client client1 = Client.Create(new ClientId(Guid.NewGuid()), user1.Id, null).Value;

        User user2 = User.Create(new UserId(Guid.NewGuid()), "username1").Value;
        Client client2 = Client.Create(new ClientId(Guid.NewGuid()), user2.Id, null).Value;

        User user3 = User.Create(new UserId(Guid.NewGuid()), "username2").Value;
        Client client3 = Client.Create(new ClientId(Guid.NewGuid()), user3.Id, null).Value;

        Group group = Group
            .Create(new GroupId(Guid.NewGuid()), new List<UserId>() { user1.Id, user2.Id, user3.Id }, null)
            .Value;

        RoomConnectionContext roomConnectionContext1 = new RoomConnectionContext(group, null, client1);
        Result callJoinResult = RoomCallingService.JoinCall(roomConnectionContext1);

        RoomConnectionContext roomConnectionContext2 =
            new RoomConnectionContext(group, roomConnectionContext1.ActiveCall, client2);
        Result callJoinResult1 = RoomCallingService.JoinCall(roomConnectionContext2);

        RoomConnectionContext roomConnectionContext3 =
            new RoomConnectionContext(group, roomConnectionContext1.ActiveCall, client3);
        Result callJoinResult2 = RoomCallingService.JoinCall(roomConnectionContext3);

        Assert.All(new List<Result>() { callJoinResult, callJoinResult1, callJoinResult2 },
            result => Assert.True(result.IsSuccess));

        Assert.NotNull(roomConnectionContext1.ActiveCall);
        Assert.Equal(CallStatus.ACTIVE, roomConnectionContext1.ActiveCall.CallStatus);
        Assert.Equal(3, ((IVoiceChat)roomConnectionContext1.ActiveCall).Clients.Count);

        RoomDisconnectionContext roomDisconnectionContext1 =
            new RoomDisconnectionContext(group, roomConnectionContext1.ActiveCall, client1, null);
        Result callDisconnectionResult1 = RoomCallingService.LeaveCall(roomDisconnectionContext1);
        Assert.True(callDisconnectionResult1.IsSuccess);
        Assert.Equal(CallStatus.ACTIVE, roomConnectionContext1.ActiveCall.CallStatus);
        Assert.Equal(2, ((IVoiceChat)roomConnectionContext1.ActiveCall).Clients.Count);

        RoomDisconnectionContext roomDisconnectionContext2 =
            new RoomDisconnectionContext(group, roomConnectionContext1.ActiveCall, client2, client3);
        Result callDisconnectionResult2 = RoomCallingService.LeaveCall(roomDisconnectionContext2);
        Assert.True(callDisconnectionResult2.IsSuccess);
        Assert.Equal(CallStatus.ENDED, roomConnectionContext1.ActiveCall.CallStatus);
        Assert.Empty(((IVoiceChat)roomConnectionContext1.ActiveCall).Clients);
    }
}