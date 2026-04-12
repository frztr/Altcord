using Domain.Aggregates.Chat;
using Domain.Aggregates.User;
using Domain.Services.Chat;

namespace Domain.Events.Chat;

public sealed record ChatMessageSentEvent(
    IChatId ChatId,
    UserId UserId,
    Guid MessageId,
    DateTime DateTimeSent,
    string Kind,
    string? Text,
    IReadOnlyList<ChatMessageSentEventAttachment> Attachments
) : IDomainEvent;
