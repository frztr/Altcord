namespace ApplicationLayer.Chat.Send;

public sealed record SendMessageAttachmentDto(
    string Type,
    string Src,
    int Size
);