using Domain.Aggregates.CallAggregate;
using Domain.Aggregates.Group;
using Domain.Aggregates.Server;
using Domain.Aggregates.TextChannel;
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
            new CallId(Guid.NewGuid()), CallStatus.ACTIVE, new GroupId(Guid.NewGuid())
        ).Value;
        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
            new VoiceConnection(call, null, null));
        Assert.Equal("If VoiceChat is Call, Room cannot be null.", ex.Message);
    }

    [Fact]
    public void CallWithMismatchedRoomThrowsInvalidOperation()
    {
        GroupId callRoomId = new GroupId(Guid.NewGuid());
        GroupId otherRoomId = new GroupId(Guid.NewGuid());
        Group otherRoom = Group.Create(otherRoomId, [new UserId(Guid.NewGuid())], null).Value;
        Call call = Call.Create(new CallId(Guid.NewGuid()), CallStatus.ACTIVE, callRoomId).Value;
        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
            new VoiceConnection(call, otherRoom, null));
        Assert.Equal("Call.Room must be equal to Room.", ex.Message);
    }

    [Fact]
    public void VoiceChannelWithNonNullRoomThrowsInvalidOperation()
    {
        ServerId serverId = new ServerId(Guid.NewGuid());
        VoiceChannel channel = VoiceChannel.Create(
            new VoiceChannelId(Guid.NewGuid()),
            "vc",
            serverId
        ).Value;
        Group room = Group.Create(new GroupId(Guid.NewGuid()), [new UserId(Guid.NewGuid())], null).Value;
        Server server = Server.Create(
            serverId,
            new UserId(Guid.NewGuid()),
            "srv",
            new List<TextChannelId>(),
            [channel.Id]
        ).Value;
        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
            new VoiceConnection(channel, room, server));
        Assert.Equal("If VoiceChat is not Call, Room must be null.", ex.Message);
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
        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
            new VoiceConnection(channel, null, null));
        Assert.Equal("If VoiceChat is VoiceChannel, Server cannot be null.", ex.Message);
    }

    [Fact]
    public void CallWithServerThrowsInvalidOperation()
    {
        CallId callId = new CallId(Guid.NewGuid());
        GroupId roomId = new GroupId(Guid.NewGuid());
        Group room = Group.Create(roomId, [new UserId(Guid.NewGuid())], callId).Value;
        Call call = Call.Create(callId, CallStatus.ACTIVE, roomId).Value;
        ServerId serverId = new ServerId(Guid.NewGuid());
        Server server = Server.Create(
            serverId,
            new UserId(Guid.NewGuid()),
            "srv"
        ).Value;
        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
            new VoiceConnection(call, room, server));
        Assert.Equal("If VoiceChat is not VoiceChannel, Server must be null.", ex.Message);
    }
}