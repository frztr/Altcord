namespace ApplicationLayer.Chat.SendMessage;

public sealed record SendMessageResultDto(
    List<Guid> MessageIds
);