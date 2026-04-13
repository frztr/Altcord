using ApplicationLayer.DTO;
using Domain.Aggregates.Server;

namespace ApplicationLayer.Socket.Server.BroadcastJob;

public sealed record UserJoinedServerBroadcastJob(
    ServerId ServerId,
    SimpleUserDto JoinedUser) : ServerBroadcastJob;