using Domain.Aggregates.Server;
using Domain.Entities.Channel;

namespace ApplicationLayer.Socket.Server.BroadcastJob;

public sealed record ChannelDeletedBroadcastJob(
    ServerId ServerId,
    IChannelId ChannelId) : ServerBroadcastJob;