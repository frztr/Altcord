using Domain.Events.Chat;

namespace ApplicationLayer.Socket.ChatMessageSentPublishing;

public sealed record ChatMessageNotification(
    IReadOnlyCollection<Guid> RecipientUserIds,
    ChatMessageSentEvent Event
);
