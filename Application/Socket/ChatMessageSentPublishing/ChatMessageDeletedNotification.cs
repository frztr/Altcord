using Domain.Events.Message;

namespace ApplicationLayer.Socket.ChatMessageSentPublishing;

public sealed record ChatMessageDeletedNotification(
    IReadOnlyList<Guid> RecipientUserIds,
    MessageDeletedEvent Event);