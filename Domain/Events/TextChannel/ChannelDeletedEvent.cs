using Domain.Aggregates.Server;
using IChannelId = Domain.Entities.Channel.IChannelId;

namespace Domain.Events.TextChannel;

/// <summary>
/// Событие удаления текстового канала
/// </summary>
public record ChannelDeletedEvent(IChannelId Id, ServerId ServerId) : IDomainEvent
{
}
