using Domain.Aggregates.Server;
using Domain.Entities.Channel;

namespace ApplicationLayer.Socket.Server.BroadcastJob;

public sealed record ChannelCreatedBroadcastJob(
    ServerId ServerId,
    IChannelId ChannelId,
    string Name,
    bool IsPrivate,
    string ChannelType) : ServerBroadcastJob;