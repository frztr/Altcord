namespace ApplicationLayer.Chat.Send;

public sealed record SendMessageResultDto(
    List<Guid> MessageIds
);