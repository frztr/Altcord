using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.Group;
using Domain.Aggregates.User;
using Domain.Entities.VoiceChat;
using Domain.Services.RoomCalling;
using Xunit.Microsoft.DependencyInjection.Abstracts;
using Xunit.Microsoft.DependencyInjection.Attributes;

namespace DomainTests.Services.RoomCalling;

public class RoomDisconnectionContextTests(ITestOutputHelper testOutputHelper, TestFixture fixture)
    : TestBedWithDI<TestFixture>(testOutputHelper, fixture)
{
    [Inject] private RoomCallingService RoomCallingService { get; set; } = null!;
    
    [Fact]
    public void ConstructorThrowsArgumentNullWhenRoomIsNull()
    {
        Group group = Group.Create(new GroupId(Guid.NewGuid()), [new UserId(Guid.NewGuid())], null).Value;
        Call call = group.BeginNewCall().Value;
        UserId member = group.Users.First();
        Client client = Client.Create(new ClientId(Guid.NewGuid()), member, null).Value;
        Assert.Throws<ArgumentNullException>(() =>
            new RoomDisconnectionContext(null!, call, client, null));
    }
    
    [Fact]
    public void ConstructorThrowsArgumentNullWhenActiveCallIsNull()
    {
        Group group = Group.Create(new GroupId(Guid.NewGuid()), [new UserId(Guid.NewGuid())], null).Value;
        UserId member = group.Users.First();
        Client client = Client.Create(new ClientId(Guid.NewGuid()), member, null).Value;
        Assert.Throws<ArgumentNullException>(() =>
            new RoomDisconnectionContext(group, null!, client, null));
    }
    
    [Fact]
    public void ConstructorThrowsArgumentNullWhenClientIsNull()
    {
        Group group = Group.Create(new GroupId(Guid.NewGuid()), [new UserId(Guid.NewGuid())], null).Value;
        Call call = group.BeginNewCall().Value;
        Assert.Throws<ArgumentNullException>(() =>
            new RoomDisconnectionContext(group, call, null!, null));
    }
    
    [Fact]
    public void ConstructorThrowsWhenRoomActiveCallIdDoesNotMatchActiveCall()
    {
        UserId userId = new UserId(Guid.NewGuid());
        Group group = Group.Create(new GroupId(Guid.NewGuid()), [userId], null).Value;
        group.BeginNewCall();
        Call otherCall = Call.Create(
            new CallId(Guid.NewGuid()),
            CallStatus.Active,
            group.Id
        ).Value;
        Client client = Client.Create(new ClientId(Guid.NewGuid()), userId, null).Value;
        InvalidDataException ex = Assert.Throws<InvalidDataException>(() =>
            new RoomDisconnectionContext(group, otherCall, client, null));
        Assert.Equal("Room.ActiveCallId.Id must be equal to ActiveCallId.Id.", ex.Message);
    }
    
    [Fact]
    public void ConstructorThrowsWhenTwoParticipantsAndLastClientMissing()
    {
        UserId u1 = new UserId(Guid.NewGuid());
        UserId u2 = new UserId(Guid.NewGuid());
        Group group = Group.Create(new GroupId(Guid.NewGuid()), [u1, u2], null).Value;
        Client client1 = Client.Create(new ClientId(Guid.NewGuid()), u1, null).Value;
        Client client2 = Client.Create(new ClientId(Guid.NewGuid()), u2, null).Value;
        RoomConnectionContext ctx1 = new RoomConnectionContext(group, null, client1);
        Assert.True(RoomCallingService.JoinCall(ctx1).IsSuccess);
        Call call = ctx1.ActiveCall!;
        RoomConnectionContext ctx2 = new RoomConnectionContext(group, call, client2);
        Assert.True(RoomCallingService.JoinCall(ctx2).IsSuccess);
        Assert.Equal(2, ((IVoiceChat)call).Clients.Count);
        InvalidDataException ex = Assert.Throws<InvalidDataException>(() =>
            new RoomDisconnectionContext(group, call, client1, null));
        Assert.Equal(
            "При отключении клиента от голосового звонка с 2 участниками, необходимо предоставить оставшийся клиент.",
            ex.Message);
    }
    
    [Fact]
    public void ConstructorThrowsWhenLastClientNotInCall()
    {
        UserId u1 = new UserId(Guid.NewGuid());
        UserId u2 = new UserId(Guid.NewGuid());
        Group group = Group.Create(new GroupId(Guid.NewGuid()), [u1, u2], null).Value;
        Client client1 = Client.Create(new ClientId(Guid.NewGuid()), u1, null).Value;
        Client client2 = Client.Create(new ClientId(Guid.NewGuid()), u2, null).Value;
        Client stranger = Client.Create(new ClientId(Guid.NewGuid()), u1, null).Value;
        RoomConnectionContext ctx1 = new RoomConnectionContext(group, null, client1);
        Assert.True(RoomCallingService.JoinCall(ctx1).IsSuccess);
        Call call = ctx1.ActiveCall!;
        RoomConnectionContext ctx2 = new RoomConnectionContext(group, call, client2);
        Assert.True(RoomCallingService.JoinCall(ctx2).IsSuccess);
        InvalidDataException ex = Assert.Throws<InvalidDataException>(() =>
            new RoomDisconnectionContext(group, call, client1, stranger));
        Assert.Equal("Остающийся в звонке клиент не связан с этим звонком", ex.Message);
    }
}