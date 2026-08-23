using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Group;
using Domain.Aggregates.Server;
using Domain.Aggregates.User;
using Domain.Aggregates.VoiceChannel;
using Domain.Services.VoiceConnection;

namespace DomainTests.Services.VoiceConnectionTesting;

public class VoiceConnectionTests
{
    [Fact]
    public void CallWithNullRoomThrowsInvalidOperation()
    {
        Call call = Call.Create(
            new CallId(Guid.NewGuid()), CallStatus.Active, new GroupId(Guid.NewGuid())
        ).Value;
        Assert.Throws<ArgumentNullException>(() =>
            new RoomVoiceConnection(null, call, null));
    }

    [Fact]
    public void CallWithMismatchedRoomThrowsInvalidOperation()
    {
        GroupId callRoomId = new GroupId(Guid.NewGuid());
        GroupId otherRoomId = new GroupId(Guid.NewGuid());
        Group otherRoom = Group.Create(otherRoomId, [new UserId(Guid.NewGuid())], null).Value;
        Call call = Call.Create(new CallId(Guid.NewGuid()), CallStatus.Active, callRoomId).Value;
        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
            new RoomVoiceConnection(otherRoom, call, null));
        Assert.Equal("Идентификатор комнаты звонка должен совпадать с идентификатором комнаты.", ex.Message);
    }

    [Fact]
    public void VoiceChannelWithNullServerThrowsInvalidOperation()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        VoiceChannel channel = VoiceChannel.Create(
            new VoiceChannelId(Guid.NewGuid()),
            "vc",
            serverId
        ).Value;
        Assert.Throws<ArgumentNullException>(() =>
            new VoiceChannelVoiceConnection(null, channel));
    }
}