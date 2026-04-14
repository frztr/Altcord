using Domain.Aggregates.Server;
using Domain.Aggregates.User;

namespace ApplicationLayer.Socket.Server.BroadcastJob;

public sealed record UserLeftServerBroadcastJob(
    ServerId ServerId,
    UserId LeftUser) : ServerBroadcastJob;