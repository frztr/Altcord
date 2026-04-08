namespace ApplicationLayer.Chat.SendMessage;

public sealed record SendMessageAttachmentDto(
    string Type,
    string Src,
    int Size
);