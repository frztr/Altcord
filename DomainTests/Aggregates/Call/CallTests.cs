using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.Group;
using Domain.Aggregates.Room;
using Domain.Aggregates.User;
using Domain.Entities.VoiceChat;
using Domain.Utils;
using Moq;

public class CallTests
{
    [Fact]
    public void CallConnectDisconnectFailCallEnded()
    {
        Call call = Call.Create(
            new CallId(Guid.NewGuid()),
            CallStatus.ENDED,
            new GroupId(Guid.NewGuid()),
            DateTime.Now
        ).Value;

        Assert.Equal(CallStatus.ENDED, call.CallStatus);

        Result connectResult = call.Connect(Client.Create(
            new ClientId(Guid.NewGuid()),
            new UserId(Guid.NewGuid())
        ).Value);
        Assert.True(connectResult.IsFailure);
        Assert.Equal("Звонок завершён.", connectResult.Error);

        Result disconnectResult = call.Disconnect(Client.Create(
            new ClientId(Guid.NewGuid()),
            new UserId(Guid.NewGuid())
        ).Value);
        Assert.True(disconnectResult.IsFailure);
        Assert.Equal("Звонок завершён.", disconnectResult.Error);
    }

    [Fact]
    public void CallBeginFailNotEmpty()
    {
        Call call = Call.Create(
            new CallId(Guid.NewGuid()),
            CallStatus.ENDED,
            new GroupId(Guid.NewGuid()),
            DateTime.Now
        ).Value;

        Result callBeginResult = call.Begin();
        Assert.True(callBeginResult.IsFailure);
        Assert.Equal("Нельзя начать звонок повторно.", callBeginResult.Error);
    }

    [Fact]
    public void CallSuccess()
    {
        var callId = new CallId(Guid.NewGuid());
        var roomId = new GroupId(Guid.NewGuid());
        Call call = Call.Create(
            callId,
            CallStatus.IDLE,
            roomId
        ).Value;
        Assert.Equal(CallStatus.IDLE, call.CallStatus);
        call.Begin();
        Assert.Equal(CallStatus.ACTIVE, call.CallStatus);
        Client client = Client.Create(
            new ClientId(Guid.NewGuid()),
            new UserId(Guid.NewGuid())
        ).Value;
        Assert.DoesNotContain(client.Id, ((IVoiceChat)call).Clients.Select(x => x.ClientId));
        call.Connect(client);
        Assert.Contains(client.Id, ((IVoiceChat)call).Clients.Select(x => x.ClientId));
        call.Disconnect(client);
        Assert.DoesNotContain(client.Id, ((IVoiceChat)call).Clients.Select(x => x.ClientId));
        Assert.Equal(CallStatus.ENDED, call.CallStatus);
        Assert.Equal(callId, call.Id);
        Assert.Equal(callId, ((IVoiceChat)call).Id);
        Assert.True(call.DateTimeBegan < call.DateTimeEnd);
        Assert.Equal(roomId, call.RoomId);
    }

    [Fact]
    public void CallCreateFailValidationFail()
    {
        Result<Call> callCreateResult = Call.Create(
            null,
            CallStatus.IDLE,
            new GroupId(Guid.NewGuid())
        );
        Assert.True(callCreateResult.IsFailure);
        Assert.Equal("Идентификатор звонка не может быть пустым.", callCreateResult.Error);

        callCreateResult = Call.Create(
            new CallId(Guid.NewGuid()),
            CallStatus.IDLE,
            null
        );
        Assert.True(callCreateResult.IsFailure);
        Assert.Equal("Идентификатор комнаты не может быть пустым.", callCreateResult.Error);
    }

    [Fact]
    public void CallEndFailureNotActive()
    {
        var callId = new CallId(Guid.NewGuid());
        var roomId = new GroupId(Guid.NewGuid());
        Call call = Call.Create(
            callId,
            CallStatus.ENDED,
            roomId
        ).Value;
        Call call2 = Call.Create(
            callId,
            CallStatus.IDLE,
            roomId
        ).Value;
        Result callEndResult = call.End();
        Assert.True(callEndResult.IsFailure);
        Assert.Equal("Нельзя завершить неактивный звонок.", callEndResult.Error);
        
        Result callEndResult2 = call2.End();
        Assert.True(callEndResult2.IsFailure);
        Assert.Equal("Нельзя завершить неактивный звонок.", callEndResult2.Error);
    }

    [Fact]
    public void CallEndSuccess()
    {
        var callId = new CallId(Guid.NewGuid());
        var roomId = new GroupId(Guid.NewGuid());
        Call call = Call.Create(
            callId,
            CallStatus.ACTIVE,
            roomId
        ).Value;
        
        Result callEndResult = call.End();
        Assert.True(callEndResult.IsSuccess);
    }
}