using Domain.Aggregates.Server;
using Domain.Entities.Channel;

namespace Domain.Events.TextChannel;

public enum ChannelCreatedEventChannelType
{
    TEXTCHANNEL,
    VOICECHANNEL
}

public sealed record ChannelCreatedEvent(
    ServerId ServerId,
    IChannelId ChannelId,
    string Name,
    bool IsPrivate,
    ChannelCreatedEventChannelType ChannelType) : IDomainEvent;
