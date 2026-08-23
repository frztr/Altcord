using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Client;
using Domain.Aggregates.Group;
using Domain.Aggregates.User;
using Domain.Entities.VoiceChat;
using Domain.Utils;

public class CallTests
{
    [Fact]
    public void CallConnectDisconnectFailCallEnded()
    {
        Call call = Call.Create(
            new CallId(Guid.NewGuid()),
            CallStatus.Ended,
            new GroupId(Guid.NewGuid()),
            DateTime.UtcNow
        ).Value;

        Assert.Equal(CallStatus.Ended, call.CallStatus);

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
            CallStatus.Ended,
            new GroupId(Guid.NewGuid()),
            DateTime.UtcNow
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
            CallStatus.Idle,
            roomId
        ).Value;
        Assert.Equal(CallStatus.Idle, call.CallStatus);
        call.Begin();
        Assert.Equal(CallStatus.Active, call.CallStatus);
        Client client = Client.Create(
            new ClientId(Guid.NewGuid()),
            new UserId(Guid.NewGuid())
        ).Value;
        Assert.DoesNotContain(client.Id, ((IVoiceChat)call).Clients.Select(x => x.ClientId));
        call.Connect(client);
        Assert.Contains(client.Id, ((IVoiceChat)call).Clients.Select(x => x.ClientId));
        call.Disconnect(client);
        Assert.DoesNotContain(client.Id, ((IVoiceChat)call).Clients.Select(x => x.ClientId));
        //Состояние звонка управляется через VoiceConnectionService. ENDED выставляется лишь после вызова End();
        Assert.Equal(CallStatus.Active, call.CallStatus);
        Assert.Equal(callId, call.Id);
        Assert.Equal(callId, ((IVoiceChat)call).Id);
        Assert.Null(call.DateTimeEnd);
        Assert.Equal(roomId, call.RoomId);
    }

    [Fact]
    public void CallCreateFailValidationFail()
    {
        Result<Call> callCreateResult = Call.Create(
            null,
            CallStatus.Idle,
            new GroupId(Guid.NewGuid())
        );
        Assert.True(callCreateResult.IsFailure);
        Assert.Equal("Идентификатор звонка не может быть пустым.", callCreateResult.Error);

        callCreateResult = Call.Create(
            new CallId(Guid.NewGuid()),
            CallStatus.Idle,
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
            CallStatus.Ended,
            roomId
        ).Value;
        Call call2 = Call.Create(
            callId,
            CallStatus.Idle,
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
            CallStatus.Active,
            roomId
        ).Value;
        
        Result callEndResult = call.End();
        Assert.True(callEndResult.IsSuccess);
    }
}