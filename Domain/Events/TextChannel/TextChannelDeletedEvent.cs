using Domain.Aggregates.TextChannel;

namespace Domain.Events.TextChannel;

/// <summary>
/// Событие удаления текстового канала
/// </summary>
public record TextChannelDeletedEvent(TextChannelId Id) : IDomainEvent
{}