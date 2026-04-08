namespace ApplicationLayer.Chat.Get;

public sealed record ChatMessageAttachmentDto(
    string Type,
    string Src,
    int Size
);