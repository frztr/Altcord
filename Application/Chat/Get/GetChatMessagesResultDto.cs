namespace ApplicationLayer.Chat.Get;

public sealed record GetChatMessagesResultDto(
    List<ChatMessageDto> Messages,
    long Total
);