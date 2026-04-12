namespace Domain.Services.Chat;

public sealed record ChatMessageSentEventAttachment(
    string Type,
    string Src,
    int Size
);
