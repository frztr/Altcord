namespace ApplicationLayer.Chat.Get;

public sealed record ChatMessageDto(
    Guid Id,
    Guid FromUserId,
    DateTime DateTimeSent,
    string Kind,
    string? Text,
    List<ChatMessageAttachmentDto> Attachments
);